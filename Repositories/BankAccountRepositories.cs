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
    public void CreateBankAccount(string name, string AccountType)
    {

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

}