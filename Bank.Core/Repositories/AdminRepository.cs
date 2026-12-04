namespace Bank.Core.Repository;

using Bank.Core.Models;
using MySql.Data.MySqlClient;
using Dapper;
using System.Data;
public class AdminRepository : IAdminRepository
{

    private readonly string _connectionString;

    public AdminRepository(string connectionString)
    {
        if (connectionString == null)
        {
            throw new ArgumentException("Något fel med connectinstringen");
        }
        _connectionString = connectionString;
    }
    public (bool status, string message) LockAccount(BankAccount account)
    {
        string newAccountNumber = account.AccountNumber;
        using IDbConnection connection = new MySqlConnection(_connectionString);
        string LockAccountSql =
        @"UPDATE BankAccount b
        SET b.LockedByAdmin = 1
        WHERE b.AccountNumber = @AccountNumber
        ";
        var result = connection.Execute(LockAccountSql, new { AccountNumber = newAccountNumber });
        if (result == 0)
        {
            return (false, "något gick fel");
        }
        else return (true, "kontot är nu låst");

    }
    public IEnumerable<BankAccount> GetAllBankAccounts()
    {
        using IDbConnection connection = new MySqlConnection(_connectionString);
        string GetAllBankAccountsSql = @"SELECT * FROM BankAccount";
        return connection.Query<BankAccount>(GetAllBankAccountsSql).ToList();
    }
    public (bool status, string message) LockUserAccount(int userAccountId)
    {
        using IDbConnection connection = new MySqlConnection(_connectionString);
        connection.Open();
        using IDbTransaction transaction = connection.BeginTransaction();
        try
        {
            bool IsLocked = connection.QueryFirstOrDefault<bool>
            (
                """
            SELECT IsLocked
            FROM UserAccount u
            WHERE  u.Id = @UserId
            LIMIT 1;
            """, new { UserId = userAccountId },
            transaction: transaction
            );
            if (IsLocked)
            {
                transaction.Rollback();
                return (true, "kontot är redan låst");
            }
            int rowsAffected = connection.Execute
            (
            @"
            UPDATE UserAccount u
            SET u.IsLocked = 1
            WHERE u.Id = @UserId
            ", new { UserId = userAccountId },
                transaction: transaction
            );
            if (rowsAffected == 0)
            {
                transaction.Rollback();
                return (false, "något gick fel");
            }
            transaction.Commit();
            return (true, "kontot är nu låst");
        }
        catch (Exception)
        {
            transaction.Rollback();
            return (false, "något gick snett");
        }
    }
    public (bool status, string message) UnLockAccount(BankAccount account)
    {
        string newAccountNumber = account.AccountNumber;
        using IDbConnection connection = new MySqlConnection(_connectionString);
        string LockAccountSql =
        @"UPDATE BankAccount b
        SET b.LockedByAdmin = 0
        WHERE b.AccountNumber = @AccountNumber
        ";
        var result = connection.Execute(LockAccountSql, new { AccountNumber = newAccountNumber });
        if (result == 0)
        {
            return (false, "något gick fel");
        }
        else return (true, "kontot är nu upplåst");

    }

}