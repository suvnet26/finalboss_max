using Xunit;
using Ui;
using Bank.Core.Repository;
using Bank.Core.Services;
using Bank.Core.Models;
namespace Internetbanken.Tests;

public class supportTicketTests
{
    [Fact]
    public void Admin_Assign_Support_Arrende()
    {
        // Given
        IUserAccounts user = new AdminAccount();
        ISupportTicketRepo fakeSupportTicketRepo = new FakeSupportRepo(user);
        ISupportTicketService fakeSupportTicketService = new FakeSupportService(fakeSupportTicketRepo, user);

        // When
        var result = fakeSupportTicketService.AssignTicketById(1);

        // Then
        Assert.False(result.succes);
    }
}
public class FakeSupportService : ISupportTicketService
{
    private readonly IUserAccounts _user;
    private readonly ISupportTicketRepo _supportTicketRepo;
    public FakeSupportService(ISupportTicketRepo supportTicketRepo, IUserAccounts user)
    {
        _supportTicketRepo = supportTicketRepo;
        _user = user;
    }
    public (bool succes, string message) AssignTicketById(int SupportTicketId)
    {
        var result = _supportTicketRepo.AssignTicketById(SupportTicketId);
        if (!result.succes)
        {
            return (false, "det gick inte att ta denna task");
        }

        else return (true, "du har tagit på dig rollen");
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
    private readonly IUserAccounts _user;
    public FakeSupportRepo(IUserAccounts user)
    {
        _user = user;
    }
    List<SupportTicket> fakeDbList = new()
{
    new SupportTicket
        {
            Id = 1,
            UserAccountId = 101,
            BankAccountId = "SE45 5000 0000 0583 9825 7466",
            Subject = "Kort spärrat utomlands",
            AssignedAdminAccountId = null,
            Status = SupportTicketStatus.Open,
            CreatedAt = new DateTime(2026, 12, 8, 9, 15, 0),
            UpdatedAt = null,
            ResolvedAt = null
        },
        new SupportTicket
        {
            Id = 2,
            UserAccountId = 102,
            BankAccountId = null,
            Subject = "Kan inte byta telefonnummer",
            AssignedAdminAccountId = 10,
            Status = SupportTicketStatus.InProgress,
            CreatedAt = new DateTime(2026, 12, 7, 14, 30, 0),
            UpdatedAt = new DateTime(2026, 12, 8, 10, 5, 0),
            ResolvedAt = null
        },
        new SupportTicket
        {
            Id = 3,
            UserAccountId = 103,
            BankAccountId = "SE12 3000 0000 0123 4567 8901",
            Subject = "Dubbeldragning på betalning",
            AssignedAdminAccountId = 12,
            Status = SupportTicketStatus.Resolved,
            CreatedAt = new DateTime(2026, 12, 5, 11, 0, 0),
            UpdatedAt = new DateTime(2026, 12, 6, 16, 20, 0),
            ResolvedAt = new DateTime(2026, 12, 6, 16, 20, 0)
        },
        new SupportTicket
        {
            Id = 4,
            UserAccountId = 101,
            BankAccountId = null,
            Subject = "Fråga om öppettider",
            AssignedAdminAccountId = 10,
            Status = SupportTicketStatus.Closed,
            CreatedAt = new DateTime(2026, 12, 1, 8, 45, 0),
            UpdatedAt = new DateTime(2026, 12, 2, 12, 0, 0),
            ResolvedAt = new DateTime(2026, 12, 2, 12, 0, 0)
        },
        new SupportTicket
        {
            Id = 5,
            UserAccountId = 104,
            BankAccountId = "SE89 9000 0000 0099 8877 6655",
            Subject = "Autogiro saknas i listan",
            AssignedAdminAccountId = null,
            Status = SupportTicketStatus.Open,
            CreatedAt = new DateTime(2026, 12, 8, 13, 10, 0),
            UpdatedAt = null,
            ResolvedAt = null
        }
};
    public (bool succes, string message) AssignTicketById(int SupportTicketId)
    {

        foreach (SupportTicket t in fakeDbList)
        {
            if (t.Id == SupportTicketId)
            {
                t.Status = SupportTicketStatus.InProgress;
                t.AssignedAdminAccountId = _user.Id;

                return (true, "du tog på dig uppdraget");
            }
        }
        return (false, "det gick inte att ta dig an uppdraget");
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
public class FakeSupportTicketClass
{
    public int Id { get; set; }
    public int UserAccountId { get; set; }
    public string? BankAccountId { get; set; }
    public string Subject { get; set; } = "Tom Text";
    public int? AssignedAdminAccountId { get; set; }
    public SupportTicketStatus Status { get; set; } = SupportTicketStatus.Open;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public override string ToString()
    {
        var bankInfo = string.IsNullOrWhiteSpace(BankAccountId) ? "" : $" | Konto: {BankAccountId}";
        var resolvedInfo = ResolvedAt.HasValue ? $" | Löst: {ResolvedAt:yyyy-MM-dd HH:mm}" : "";

        return $"#{Id} [{Status}] {Subject} (Användare: {UserAccountId}{bankInfo}, Skapad: {CreatedAt:yyyy-MM-dd HH:mm}{resolvedInfo})";
    }

}