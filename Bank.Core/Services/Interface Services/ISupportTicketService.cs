namespace Bank.Core.Services;

using Bank.Core.Repository;
using Bank.Core.Models;
public interface ISupportTicketService
{
    IEnumerable<SupportTicket> GetOpenSupportTickets();
    IEnumerable<SupportTicket> GetUnassignedOpenTickets();
    (bool succes, string message) AssignTicketById(int SupportTicketId, int adminId);
    (bool succes, string message, IEnumerable<SupportTicket>? supportTickets) GetAssignedTickets(int adminId);
    public Ticket? CreateTicket(int adminId, int supportTicketId, string message);
}