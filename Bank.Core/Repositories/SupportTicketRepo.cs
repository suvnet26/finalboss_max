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
            WHERE SupportTicket.Status = 'Open' AND SupportTicket.AssignedAdminAccountId = NULL
            ORDER BY SupportTicket.CreatedAt ASC
        ";
        return connection.Query<SupportTicket>(GetUnassignedOpenTicketsSql);
    }
    public (bool succes, string message) AssignTicketById(int SupportTicketId)
    {
        return (true, "bra");
    }
}