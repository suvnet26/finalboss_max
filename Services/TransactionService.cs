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
}
