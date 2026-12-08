namespace Bank.Core.Services;

using Bank.Core.Repository;
using Bank.Core.Models;
public class SupportTicketService : ISupportTicketService
{
    private readonly ISupportTicketRepo _supportTicketRepo;
    public SupportTicketService(ISupportTicketRepo supportTicketRepo)
    {
        _supportTicketRepo = supportTicketRepo;
    }
    public IEnumerable<SupportTicket> GetOpenSupportTickets()
    {
        var tickets = _supportTicketRepo.GetOpenSupportTickets();
        return tickets;
    }

    public IEnumerable<SupportTicket> GetUnassignedOpenTickets()
    {
        var tickets = _supportTicketRepo.GetUnassignedOpenTickets();
        return tickets;
    }
    public (bool succes, string message) AssignTicketById(int SupportTicketId, int adminId)
    {
        var result = _supportTicketRepo.AssignTicketById(SupportTicketId, adminId);
        return result;
    }
}