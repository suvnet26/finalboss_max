using MySql.Data.MySqlClient;
using Dapper;
using System.Data;
public class BankAccountRepositories
{
    private readonly string _connectionString;

    public BankAccountRepositories(string connectionString)
    {
        _connectionString = connectionString;
    }
    public BankAccount? CreateBankAccount(int accountTypeId, string name, string accountNumber, int HeadOwnerId)
    {
        using IDbConnection connection = new MySqlConnection(_connectionString);
        string CreateBankAccountSql = @"
                                        INSERT INTO BankAccount
                                        (Name, AccountNumber, Balance, LockedByAdmin, AccountTypeId, HeadOwnerId)
                                        VALUES (@Name, @AccountNumber, @Balance, @LockedByAdmin, @AccountTypeId, @HeadOwnerId);
                                        SELECT * FROM BankAccount
                                        WHERE Id = LAST_INSERT_ID();
                                        ";

        return connection.QueryFirstOrDefault<BankAccount>(CreateBankAccountSql, new
        {
            Name = name,
            AccountNumber = accountNumber,
            Balance = 0,
            LockedByAdmin = false,
            AccountTypeId = accountTypeId,
            HeadOwnerId = HeadOwnerId
        });

    }

    public IEnumerable<AccountType> GetAccountTypes()
    {
        using IDbConnection connection = new MySqlConnection(_connectionString);
        string GetAccountTypesSql = @"
                                    SELECT AccountType.Id, AccountType.Name, AccountType.Interest
                                    FROM AccountType
                                    ORDER BY NAME DESC
                                    ";
        return connection.Query<AccountType>(GetAccountTypesSql);
    }

    public string? GetAccountTypeName(int typeId)
    {
        using IDbConnection connection = new MySqlConnection(_connectionString);
        string GetAccountTypeNameSql = @"
                                        SELECT AccountType.Name FROM AccountType
                                        WHERE AccountType.Id = @typeId
                                        ";
        return connection.QueryFirstOrDefault<string>(GetAccountTypeNameSql, new { typeId });
    }

    public IEnumerable<BankAccount> GetBankAccounts(int userId)
    {
        using IDbConnection connection = new MySqlConnection(_connectionString);
        string GetBankAccounts = @"
                                SELECT DISTINCT BankAccount.*
                                FROM BankAccount
                                LEFT JOIN UserToBankAccount ON UserToBankAccount.BankAccountId = BankAccount.Id
                                WHERE BankAccount.HeadOwnerId = @userId
                                OR UserToBankAccount.UserAccountId = @userId;
                                ";
        return connection.Query<BankAccount>(GetBankAccounts, new
        {
            userId
        });
    }

    public BankAccount? ChangeNameOnBankAccount(string accountNumber, string newName, int userId)
    {
        using IDbConnection connection = new MySqlConnection(_connectionString);
        string ChangeNameOnBankAccountSql = @"
                                            UPDATE BankAccount b
                                            SET b.Name = @Name
                                            WHERE b.AccountNumber = @AccountNumber
                                            AND b.HeadOwnerId = @UserId;
                                            SELECT * FROM BankAccount b
                                            WHERE b.AccountNumber = @AccountNumber
                                            AND b.HeadOwnerId = @UserId;
                                            ";
        return connection.QueryFirstOrDefault<BankAccount>(ChangeNameOnBankAccountSql, new { Name = newName, AccountNumber = accountNumber, UserId = userId });
    }

    public UserAccount AddMember(int userId, string personalnumber, int addMemberId)
    {
        return
    }

}