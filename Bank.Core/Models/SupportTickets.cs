public class SupportTicket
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

public class Ticket
{
    public int Id { get; set; }
    public int SupportTicketId { get; set; }
    public DateTime Timestamp { get; set; }
    public int? AdminAccountId { get; set; }
    public int? UserAccountId { get; set; }
    public string Message { get; set; } = string.Empty;
}
public enum SupportTicketStatus
{
    Open,
    InProgress,
    Resolved,
    Closed
}

