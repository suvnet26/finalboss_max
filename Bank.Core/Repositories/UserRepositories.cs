namespace Bank.Core.Repository;

using Bank.Core.Models;
using MySql.Data.MySqlClient;
using Dapper;
using System.Data;
using Microsoft.VisualBasic;

public class UserRepository : IUserRepository
{
    private readonly string _connectionString;
    public UserRepository(string connectionString)
    {
        _connectionString = connectionString;
    }


    public UserAccount? CreateAccount(string fname, string lname, string personalnumber, string hashedPassword)
    {
        using IDbConnection connection = new MySqlConnection(_connectionString);

        string CreateUserAccountSql = """
                            INSERT INTO UserAccount (FName, LName, PersonalNumber, Password)
                            VALUES (@fname, @lname, @personalnumber, @password);
                            SELECT * FROM UserAccount
                            WHERE UserAccount.Id = LAST_INSERT_ID();
                            """;

        return connection.QueryFirstOrDefault<UserAccount>(CreateUserAccountSql, new
        {
            fname,
            lname,
            personalnumber,
            password = hashedPassword
        });
    }

    public UserAccount? GetUserByPersonalNumber(string personalnumber)
    {
        using IDbConnection connection = new MySqlConnection(_connectionString);

        string sql = """
                 SELECT Id, FName, LName, PersonalNumber, Password, IsLocked
                 FROM UserAccount
                 WHERE PersonalNumber = @personalnumber;
                 """;

        return connection.QueryFirstOrDefault<UserAccount>(sql, new { personalnumber });
    }

    public AdminAccount? GetAdminByPersonalNumber(string personalnumber)
    {
        using IDbConnection connection = new MySqlConnection(_connectionString);

        string sql = """
                 SELECT Id, Name, PersonalNumber, Password
                 FROM AdminAccount
                 WHERE PersonalNumber = @personalnumber;
                 """;

        return connection.QueryFirstOrDefault<AdminAccount>(sql, new { personalnumber });
    }
    public IEnumerable<UserAccount> GetAllUsers()
    {
        using IDbConnection connection = new MySqlConnection(_connectionString);
        string GetAllUsersSql = @"
                                SELECT u.Id, u.FName, u.LName, u.PersonalNumber
                                FROM UserAccount u
                                ";
        return connection.Query<UserAccount>(GetAllUsersSql);
    }
    public (bool status, string message) AddMemberToAccount(int userId, string BankAccountNumber, int UserToAddId)
    {
        using IDbConnection connection = new MySqlConnection(_connectionString);
        connection.Open();
        using IDbTransaction transaction = connection.BeginTransaction();
        try
        {
            int? BankAccId = connection.QuerySingleOrDefault<int?>
            (
                @"SELECT DISTINCT b.Id
                FROM BankAccount b
                WHERE b.AccountNumber = @BankAccountNumber 
                And b.HeadOwnerId = @userId",
                new { BankAccountNumber = BankAccountNumber, userId = userId },
                transaction: transaction
            );
            if (BankAccId == null)
            {
                transaction.Rollback();
                return (false, "Fanns inget bank konto kopplat till det numret");
            }

            int rowsAffected = connection.Execute
            (
                @"
                    INSERT INTO UserToBankAccount (UserAccountId, BankAccountId)
                    VALUES(@UserToAddId, @BankAccId)
                ", new { UserToAddId = UserToAddId, BankAccId = BankAccId },
                transaction: transaction
            );
            if (rowsAffected == 0)
            {
                transaction.Rollback();
                return (false, "någonting misslyckades");
            }
            transaction.Commit();
            return (true, "Medlemmen lades till");
        }
        catch (Exception)
        {
            transaction.Rollback();
            return (false, "något gick snett");
        }
    }
}
