namespace Bank.Core.Repository;

using Bank.Core.Models;
using MySql.Data.MySqlClient;
using Dapper;
using System.Data;

public class TransactionRepository : ITransactionRepository
{
    private readonly string _connectionString;
    public TransactionRepository(string connectionString)
    {
        _connectionString = connectionString;
    }
    public IEnumerable<TransactionHistoryDto> GetHistoryOnAllAccounts(int userId)
    {
        using IDbConnection connection = new MySqlConnection(_connectionString);
        string sql = @"
            SELECT DISTINCT t.Id,t.FromBankAccountId, fromAcc.Name AS FromAccountName,t.ToBankAccountId,
            toAcc.Name AS ToAccountName,t.ExternalAccount,
            t.TransactionTimeStamp,t.Message, t.Amount, t.BalanceAtTransaction
            FROM Transactions t
            LEFT JOIN UserToBankAccount utba 
            ON t.FromBankAccountId = utba.BankAccountId 
            OR t.ToBankAccountId = utba.BankAccountId
            LEFT JOIN BankAccount fromAcc ON t.FromBankAccountId = fromAcc.Id
            LEFT JOIN BankAccount toAcc ON t.ToBankAccountId = toAcc.Id
            WHERE utba.UserAccountId = @userId or toAcc.HeadOwnerId = @userId or fromAcc.HeadOwnerId = @userId
            ORDER BY t.TransactionTimeStamp DESC, t.ToBankAccountId DESC;
            ";


        return connection.Query<TransactionHistoryDto>(sql, new { userId = userId });
    }

    public (bool status, string message) WithDrawFromAccountNumber(int userId, decimal amaount, string fromAcc)
    {
        using IDbConnection connection = new MySqlConnection(_connectionString);
        connection.Open();
        using IDbTransaction transaction = connection.BeginTransaction();
        try
        {

            int? BankAccId = connection.QuerySingleOrDefault<int?>
            (
                @"SELECT DISTINCT B.Id FROM BankAccount B
                left join UserToBankAccount utba on utba.BankAccountId = B.Id
                WHERE B.AccountNumber = @fromAcc 
                And (B.HeadOwnerId = @userId OR utba.UserAccountId = @userId)",
                new { userId = userId, fromAcc = fromAcc },
                transaction: transaction
            );
            if (BankAccId == null)
            {
                transaction.Rollback();
                return (false, "Hittade inget konto som tillhör");
            }

            int rowsAffected = connection.Execute
            (
                @"
                INSERT INTO Transactions
                (FromBankAccountId, ToBankAccountId, ExternalAccount,
                TransactionTimeStamp, Amount)
                values(@FromBankAccount, null, null, current_timestamp, @Amount)
                ", new { FromBankAccount = BankAccId, Amount = amaount },
                transaction: transaction
            );
            if (rowsAffected != 1)
            {
                transaction.Rollback();
                return (false, "Updateringen Misslyckades");
            }
            var Withdraw = connection.Execute
            (
                @"
                Update BankAccount
                set BankAccount.Balance = BankAccount.Balance - @BalanceToWithdraw
                where BankAccount.Id = @BankAccountId AND BankAccount.Balance >= @amount
                ", new { BankaccountId = BankAccId, BalanceToWithDraw = amaount, amount = amaount },
                transaction: transaction
            );
            if (Withdraw != 1)
            {
                transaction.Rollback();
                return (false, "du har inte tillräckligt med pengar");
            }
            transaction.Commit();
            return (true, "uttaget gick igenom");
        }
        catch (Exception)
        {
            transaction.Rollback();
            return (false, "något gick fel");
        }
    }

    public (bool status, string message) InternalTransaction(int userId, decimal amount, string fromAcc, string toAcc)
    {
        using IDbConnection connection = new MySqlConnection(_connectionString);
        connection.Open();
        using IDbTransaction transaction = connection.BeginTransaction();
        try
        {
            int? fromBankAccId = connection.QueryFirstOrDefault<int?>
            (
            @"SELECT DISTINCT B.Id FROM BankAccount B
                left join UserToBankAccount utba on utba.BankAccountId = B.Id
                WHERE B.AccountNumber = @fromAcc 
                And (B.HeadOwnerId = @userId OR utba.UserAccountId = @userId)",
                new { userId = userId, fromAcc = fromAcc },
                transaction: transaction
            );
            if (fromBankAccId == null)
            {
                transaction.Rollback();
                return (false, "Hittade inget konto som tillhör");
            }
            int? toBankAccId = connection.QueryFirstOrDefault<int?>
            (
                @"
                    SELECT b.Id
                    from BankAccount b
                    Where b.AccountNumber = @BankAccountNumber
                ", new { BankAccountNumber = toAcc },
                transaction: transaction
            );
            if (toBankAccId == null)
            {
                transaction.Rollback();
                return (false, "fanns inget bank konto med det numret");
            }
            int? rowsAffected = connection.Execute
            (
                @"
                INSERT INTO Transactions
                (FromBankAccountId, ToBankAccountId, ExternalAccount,
                TransactionTimeStamp, Amount)
                values(@FromBankAccountId, @ToBankAccountId, null, current_timestamp, @Amount)
                ", new { FromBankAccountId = fromBankAccId, ToBankAccountId = toBankAccId, Amount = amount },
                transaction: transaction
            );
            if (rowsAffected == null)
            {
                transaction.Rollback();
                return (false, "transaktionen gick inte igenom");
            }
            int TransferTo = connection.Execute
            (
                @"
                    UPDATE BankAccount b
                    SET b.Balance = b.Balance + @amount
                    where b.Id = @ToBankAccountId
                ", new
                { ToBankAccountId = toBankAccId, amount = amount },
                transaction: transaction
            );
            if (TransferTo == 0)
            {
                transaction.Rollback();
                return (false, "Kunde inte föra över till mottagarens konto");
            }
            int transferFrom = connection.Execute
            (
                @"
                    UPDATE BankAccount b
                    SET b.Balance = b.Balance - @amount
                    where b.Id = @FromBankAccountId AND b.Balance >= @amount
                ", new { FromBankAccountId = fromBankAccId, amount = amount },
                transaction: transaction
            );
            if (transferFrom == 0)
            {
                transaction.Rollback();
                return (false, "du hade inte tillräckligt med pengar på ditt konto");
            }
            transaction.Commit();
            return (true, $"överföringen gick igenom. Du förde över Kr");
        }
        catch (Exception)
        {
            transaction.Rollback();
            return (false, "något gick fel");
        }


    }
    public (bool succes, string message, AutoGiro? autoGiro) AutoGiro(int userId, decimal amount, string fromAccount, string toAccount, DateTime dateTime, string? message)
    {
        using IDbConnection connection = new MySqlConnection(_connectionString);
        connection.Open();
        using IDbTransaction transaction = connection.BeginTransaction();
        //trigger på update på databasen så att inte transaktionen kan ske ifall balancet inte finns
        // balance at transaction måste vara högre än amount
        try
        {
            int? fromBankAccId = connection.QueryFirstOrDefault<int?>
            (
            @"SELECT DISTINCT B.Id 
            FROM BankAccount B
            LEFT JOIN UserToBankAccount utba ON utba.BankAccountId = B.Id
            WHERE B.AccountNumber = @fromAcc 
            AND (B.HeadOwnerId = @userId OR utba.UserAccountId = @userId)
            AND B.IsActive = TRUE 
            AND B.LockedByAdmin = FALSE",
                new { userId, fromAcc = fromAccount },
                transaction: transaction
            );
            if (fromBankAccId == null)
            {
                transaction.Rollback();
                return (false, "Hittade inget aktivt konto som tillhör dig.", null);
            }
            int? toBankAccId = connection.QueryFirstOrDefault<int?>
            (
            @"SELECT Id FROM BankAccount 
            WHERE AccountNumber = @toAcc AND IsActive = TRUE AND LockedByAdmin = FALSE",
            new { toAcc = toAccount },
            transaction: transaction
            );
            if (toBankAccId == null)
            {
                transaction.Rollback();
                return (false, "Mottagarkontot finns inte eller är inaktivt.", null);
            }

            if (fromAccount == toAccount)
            {
                transaction.Rollback();
                return (false, "Du kan inte skapa ett autogiro till samma konto.", null);
            }
            string sql = @"INSERT INTO AutoGiro 
                   (Amount, Message, FromAccountNumber, ToAccountNumber, WhenToHappen, CreatedAt, DidHappen)
                   VALUES 
                   (@Amount, @Message, @FromAccountNumber, @ToAccountNumber, @WhenToHappen, CURDATE(), FALSE);
                   SELECT * FROM AutoGiro WHERE Id = LAST_INSERT_ID();";

            AutoGiro? createdAutoGiro = connection.QueryFirstOrDefault<AutoGiro>(
                sql,
                new
                {
                    Amount = amount,
                    Message = string.IsNullOrWhiteSpace(message) ? "Autogiro" : message,
                    FromAccountNumber = fromAccount,
                    ToAccountNumber = toAccount,
                    WhenToHappen = dateTime.Date
                },
                transaction: transaction
            );

            if (createdAutoGiro == null)
            {
                transaction.Rollback();
                return (false, "Något gick fel när autogirot skulle skapas.", null);
            }

            // 4. Bekräfta transaktionen!
            transaction.Commit();
            return (true, "Autogirot är registrerat och väntar på att dras.", createdAutoGiro);
        }
        catch (Exception)
        {
            transaction.Rollback();
            return (false, "Ett fel inträffade.", null);
        }

    }
}

