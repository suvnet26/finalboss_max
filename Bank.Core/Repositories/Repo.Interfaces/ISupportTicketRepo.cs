namespace Bank.Core.Repository;

using Bank.Core.Models;

public interface ISupportTicketRepo
{
    IEnumerable<SupportTicket> GetOpenSupportTickets();

    IEnumerable<SupportTicket> GetUnassignedOpenTickets();
    (bool succes, string message) AssignTicketById(int SupportTicketId, int adminId);
}