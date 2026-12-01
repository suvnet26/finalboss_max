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



    public (bool succes, string message) WithDraw(int userId, decimal amaount, string fromaccount, string toAcc)
    {
        var result = _transactionRepository.WithDrawFromAccountNumber(userId, amaount, toAcc);
        return result;
    }
}
