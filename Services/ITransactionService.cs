public interface ITransactionService
{
    List<TransactionHistoryDto> GetTransactionHistory(int userId);
    (bool succes, string message) WithDraw(int userId, decimal amaount, string fromaccount);
}