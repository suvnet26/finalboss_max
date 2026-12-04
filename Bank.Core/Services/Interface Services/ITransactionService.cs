namespace Bank.Core.Services;

using Bank.Core.Models;
public interface ITransactionService
{
    List<TransactionHistoryDto> GetTransactionHistory(int userId);
    (bool succes, string message) WithDraw(int userId, decimal amaount, string fromaccount);

    (bool succes, string message) InternalTransaction(int userId, decimal amount, string fromAccount, string toAccount);
}