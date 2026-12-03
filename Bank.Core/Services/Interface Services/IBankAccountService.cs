namespace Models;

public interface IBankAccountService
{
    BankAccount? ChangeNameOnBankAccount(string accountNumber, string newName, int userId);
    public IEnumerable<BankAccount> GetBankAccounts(int userId);
    string? GetAccountTypeName(int typeId);
    public IEnumerable<AccountType> GetAccountTypes();
    BankAccount? CreateBankAccountService(string AccountType, string Name, int headOwnerId);

}