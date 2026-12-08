using Xunit;
using Ui;
using Bank.Core.Repository;
using Bank.Core.Services;
namespace Internetbanken.Tests;

public class supportTicketTests
{
    [Fact]
    public void Admin_Assign_Support_Arrende()
    {
        ISupportTicketRepo FakesupportTicketRepo = new FakeSupportRepo();
        ISupportTicketService FakesupportTicketService = new FakeSupportService();
        // Given

        // When

        // Then
    }
}
public class FakeSupportService : ISupportTicketService
{
    public (bool succes, string message) AssignTicketById(int SupportTicketId)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<SupportTicket> GetOpenSupportTickets()
    {
        throw new NotImplementedException();
    }

    public IEnumerable<SupportTicket> GetUnassignedOpenTickets()
    {
        throw new NotImplementedException();
    }
}
public class FakeSupportRepo : ISupportTicketRepo
{
    public (bool succes, string message) AssignTicketById(int SupportTicketId)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<SupportTicket> GetOpenSupportTickets()
    {
        throw new NotImplementedException();
    }

    public IEnumerable<SupportTicket> GetUnassignedOpenTickets()
    {
        throw new NotImplementedException();
    }
}