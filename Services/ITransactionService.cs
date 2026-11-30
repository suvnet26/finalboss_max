public interface ITransactionService
{
    public List<TransactionHistoryDto> GetTransactionHistory(int userId);
}