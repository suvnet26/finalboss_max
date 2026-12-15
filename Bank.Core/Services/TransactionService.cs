namespace Bank.Core.Services;

using Bank.Core.Models;
using Bank.Core.Repository;
public class TransactionService : ITransactionService
{
    private readonly TransactionRepository _transactionRepository;

    public TransactionService(TransactionRepository transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    public List<TransactionHistoryDto> GetTransactionHistory(int userId)
    {
        return _transactionRepository.GetHistoryOnAllAccounts(userId).ToList();
    }



    public (bool succes, string message) WithDraw(int userId, decimal amaount, string fromaccount)
    {
        return _transactionRepository.WithDrawFromAccountNumber(userId, amaount, fromaccount);

    }

    public (bool succes, string message) InternalTransaction(int userId, decimal amount, string fromAccount, string toAccount)
    {
        return _transactionRepository.InternalTransaction(userId, amount, fromAccount, toAccount);
    }

    public (bool succes, string message, AutoGiro? autoGiro) AutoGiro(int userId, decimal amount, string? fromAccount, string? toAccount, DateTime dateTime, string? message)
    {
        var result = _transactionRepository.AutoGiro(userId, amount, fromAccount!, toAccount!, dateTime, message);
        return result;
    }

}
