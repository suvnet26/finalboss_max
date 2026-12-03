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

}