namespace Services;

public interface IBankAccountService
{
    IEnumerable<AccountType> GetAccountTypes();
    BankAccount? CreateBankAccountService(string AccountType, string Name, int headOwnerId);
    string? GetAccountTypeName(int typeId);
    IEnumerable<BankAccount> GetBankAccounts(int userId);
    public BankAccount? ChangeNameOnBankAccount(string accountNumber, string newName, int userId);
}
