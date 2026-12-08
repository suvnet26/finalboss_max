namespace Bank.Core.Repository;

using Bank.Core.Models;
using MySql.Data.MySqlClient;
using Dapper;
using System.Data;
public class SupportTicketRepo : ISupportTicketRepo
{
    private readonly string _connectionString;
    public SupportTicketRepo(string connectionString)
    {
        if (connectionString == null)
        {
            throw new ArgumentException("Något fel med connectinstringen");
        }
        _connectionString = connectionString;
    }

    public IEnumerable<SupportTicket> GetOpenSupportTickets()
    {
        using IDbConnection connection = new MySqlConnection(_connectionString);
        string GetOpenSupportTicketsSql =
        @"
            SELECT * FROM SupportTicket
            WHERE SupportTicket.Status = 'Open'
            ORDER BY SupportTicket.CreatedAt ASC
        ";
        return connection.Query<SupportTicket>(GetOpenSupportTicketsSql);
    }

    public IEnumerable<SupportTicket> GetUnassignedOpenTickets()
    {
        using IDbConnection connection = new MySqlConnection(_connectionString);
        string GetUnassignedOpenTicketsSql =
        @"
            SELECT * FROM SupportTicket
            WHERE SupportTicket.Status = 'Open' AND SupportTicket.AssignedAdminAccountId is NULL
            ORDER BY SupportTicket.CreatedAt ASC
        ";
        return connection.Query<SupportTicket>(GetUnassignedOpenTicketsSql);
    }
    public (bool succes, string message) AssignTicketById(int SupportTicketId, int adminId)
    {
        using IDbConnection connection = new MySqlConnection(_connectionString);
        connection.Open();
        using IDbTransaction transaction = connection.BeginTransaction();
        try
        {
            string sql = """
            UPDATE SupportTicket
            SET AssignedAdminAccountId = @AdminId,
                Status = 'InProgress',
                UpdatedAt = @UpdatedAt
            WHERE Id = @SupportTicketId AND Status = 'Open' AND AssignedAdminAccountId IS NULL;
            """;

            int rowsAffected = connection.Execute(
                sql,
                new
                {
                    AdminId = adminId,
                    SupportTicketId = SupportTicketId,
                    UpdatedAt = DateTime.UtcNow
                },
                transaction: transaction);

            if (rowsAffected == 0)
            {
                transaction.Rollback();
                return (false, "Ärendet hittades inte.");
            }
            transaction.Commit();
            return (true, "du har tagit på dig ärendet");
        }
        catch (Exception)
        {
            transaction.Rollback();
            return (false, "Ett fel uppstod vid registreringen");
        }
    }
}