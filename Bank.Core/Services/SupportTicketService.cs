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
    public (bool succes, string message, IEnumerable<SupportTicket>? supportTickets) GetAssignedTickets(int adminId)
    {
        var result = _supportTicketRepo.GetAssignedTickets(adminId);
        return result;
    }
    public Ticket? CreateTicket(int adminId, int supportTicketId, string message)
    {
        var ticket = GetAssignedTickets(adminId);
        if (ticket.supportTickets is null)
        {
            return null;
        }
        foreach (SupportTicket t in ticket.supportTickets)
        {
            if (t.Id == supportTicketId && t.AssignedAdminAccountId == adminId)
            {
                return _supportTicketRepo.CreateTicket(adminId, supportTicketId, message);
            }
        }
        return null;
    }
    public (IEnumerable<Ticket?> ticket, UserAccount? user) GetConversationOnId(int SupportTicketId)
    {
        return _supportTicketRepo.GetConversationOnId(SupportTicketId);
    }
}