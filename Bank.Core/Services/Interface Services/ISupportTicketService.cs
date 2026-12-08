namespace Bank.Core.Services;

using Bank.Core.Repository;
using Bank.Core.Models;
public interface ISupportTicketService
{
    IEnumerable<SupportTicket> GetOpenSupportTickets();
    IEnumerable<SupportTicket> GetUnassignedOpenTickets();
    (bool succes, string message) AssignTicketById(int SupportTicketId, int adminId);
}