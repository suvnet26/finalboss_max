using MySql.Data.MySqlClient;
using Dapper;
using System.Data;

public class TransactionRepository : ITransactionService
{
    private readonly string _connectionString;

    public TransactionRepository(string connectionString)
    {
        _connectionString = connectionString;
    }
}