namespace Bank.Core.Models;


public record Transaction
{
    public int Id { get; init; }
    public int? FromBankAccountId { get; init; }
    public int? ToBankAccountId { get; init; }
    public string? ExternalAccount { get; init; }
    public DateTime TransactionTimeStamp { get; init; }
    public string? Message { get; init; }
    public decimal Amount { get; init; }
    public decimal BalanceAtTransaction { get; init; }
}
public record TransactionHistoryDto
{

    public int Id { get; init; }
    public int? FromBankAccountId { get; init; }
    public string? FromAccountName { get; init; }
    public int? ToBankAccountId { get; init; }
    public string? ToAccountName { get; init; }
    public string? ExternalAccount { get; init; }
    public DateTime TransactionTimeStamp { get; init; }
    public string? Message { get; init; }
    public decimal Amount { get; init; }
    public decimal BalanceAtTransaction { get; init; }

}
public record AutoGiro
{
    public int Id { get; set; }
    public int FromAccountId { get; set; }
    public int ToAccountId { get; set; }
    public decimal Amount { get; set; }
    public string? Message { get; set; }
    public DateTime WhenToHappen { get; set; }
    public DateTime? CreatedAt { get; set; }
    public bool DidHappen { get; set; }
}

