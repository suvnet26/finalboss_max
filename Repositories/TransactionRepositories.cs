using MySql.Data.MySqlClient;
using Dapper;
using System.Data;

public class TransactionRepository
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
            INNER JOIN UserToBankAccount utba 
            ON t.FromBankAccountId = utba.BankAccountId 
            OR t.ToBankAccountId = utba.BankAccountId
            LEFT JOIN BankAccount fromAcc ON t.FromBankAccountId = fromAcc.Id
            LEFT JOIN BankAccount toAcc ON t.ToBankAccountId = toAcc.Id
            WHERE utba.UserAccountId = @userId
            ORDER BY t.TransactionTimeStamp DESC, t.ToBankAccountId DESC;
                    ";

        return connection.Query<TransactionHistoryDto>(sql, new { userId = userId });
    }



}