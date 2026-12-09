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
    public (bool succes, string message, IEnumerable<SupportTicket>? supportTickets) GetAssignedTickets(int adminId)
    {
        using IDbConnection connection = new MySqlConnection(_connectionString);
        string GetAssignedTicketsSql =
        @"
        SELECT * FROM SupportTicket
        WHERE SupportTicket.AssignedAdminAccountId = @AdminId AND SupportTicket.Status = 'InProgress'
        order by SupportTicket.CreatedAt ASC
        ";
        var tickets = connection.Query<SupportTicket>(GetAssignedTicketsSql, new { AdminId = adminId });
        if (!tickets.Any())
        {
            return (false, "Du har inga tickets kopplade till dig", null);
        }
        else return (true, "det här är dina tickets", tickets);
    }
    public Ticket? CreateTicket(int adminId, int supportTicketId, string message)
    {
        using IDbConnection connection = new MySqlConnection(_connectionString);
        connection.Open();
        using IDbTransaction transaction = connection.BeginTransaction();
        try
        {
            string checkExistingTicket =
            @"
            SELECT * FROM SupportTicket
            Where SupportTicket.Id = @SupportTicketId
            ";
            IEnumerable<SupportTicket?> ticket = connection.Query<SupportTicket>(checkExistingTicket,
            new
            {
                SupportTicketId = supportTicketId
            },
            transaction: transaction
            );
            if (!ticket.Any())
            {
                transaction.Rollback();
                return null;
            }
            string insertIntoTicketSql =
            @"
                INSERT INTO Ticket(SupportTicketId,AdminAccountId,Message)
                VALUES (@SupportTicketId, @AdminAccountId, @Message)
            ";
            int insertIntoTicket = connection.Execute(insertIntoTicketSql,
            new
            {
                SupportTicketId = supportTicketId,
                AdminAccountId = adminId,
                Message = message,
            },
            transaction: transaction
            );
            if (insertIntoTicket == 0)
            {
                transaction.Rollback();
                return null;
            }
            string selectedTicketSql =
            @"
                SELECT * FROM Ticket
                WHERE Id = LAST_INSERT_ID()
            ";
            Ticket? createdTicket = connection.QueryFirstOrDefault<Ticket>
            (
                selectedTicketSql,
                transaction: transaction
            );
            if (createdTicket is null)
            {
                transaction.Rollback();
                return null;
            }
            transaction.Commit();
            return createdTicket;
        }
        catch (Exception)
        {
            transaction.Rollback();
            throw;
        }
    }
    public (IEnumerable<Ticket?> ticket, UserAccount? user) GetConversationOnId(int SupportTicketId)
    {
        using IDbConnection connection = new MySqlConnection(_connectionString);
        connection.Open();
        using IDbTransaction transaction = connection.BeginTransaction();
        try
        {
            string GetConversationOnIdSql =
            @"
        SELECT * FROM Ticket
        WHERE SupportTicketId = @SupportTicketId
        ";
            IEnumerable<Ticket?> tickets = connection.Query<Ticket?>
            (
                GetConversationOnIdSql, new
                {
                    SupportTicketId = SupportTicketId
                }, transaction: transaction
            );
            List<Ticket?> ticketList = tickets.ToList();
            if (ticketList.Count == 0)
            {
                transaction.Rollback();
                return (null, null);
            }
            string getUserAccountSql =
        @"
        SELECT * FROM UserAccount
        INNER JOIN SupportTicket ON SupportTicket.UserAccountId = UserAccount.Id
        WHERE SupportTicket.Id = @SupportTicketId;
        ";
            UserAccount? user = connection.QueryFirstOrDefault<UserAccount?>
            (
                getUserAccountSql,
                new
                {
                    SupportTicketId = SupportTicketId
                },
                transaction: transaction
            );
            if (user is null)
            {
                transaction.Rollback();
                return (tickets, null);
            }
            transaction.Commit();
            return (ticketList, user);
        }
        catch (Exception)
        {
            transaction.Rollback();
            return (null, null);
        }

    }
}