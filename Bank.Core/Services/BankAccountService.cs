namespace Bank.Core.Services;

using Bank.Core.Models;
using Bank.Core.Repository;
public class BankAccountService : IBankAccountService
{
    public BankAccountService(BankAccountRepositories bankAccountRepositoriy)
    {
        _BankAccountRepositories = bankAccountRepositoriy;
    }

    private readonly BankAccountRepositories _BankAccountRepositories;
    public IEnumerable<AccountType> GetAccountTypes()
    {
        return _BankAccountRepositories.GetAccountTypes();
    }

    public BankAccount? CreateBankAccountService(string AccountType, string Name, int headOwnerId)
    {
        string Number = GenerateUniqeBankAccountNumber();
        int accountTypeId = int.Parse(AccountType);
        return _BankAccountRepositories.CreateBankAccount(accountTypeId, Name, Number, headOwnerId);
    }

    public string? GetAccountTypeName(int typeId)
    {
        return _BankAccountRepositories.GetAccountTypeName(typeId);

    }

    private string GenerateUniqeBankAccountNumber()
    {
        string AccountNumber;
        int randomnumbers = Random.Shared.Next(1000000, 10000000);
        AccountNumber = $"1337-{randomnumbers}";
        return AccountNumber;
    }

    public IEnumerable<BankAccount> GetBankAccounts(int userId)
    {
        return _BankAccountRepositories.GetBankAccounts(userId);
    }
    public BankAccount? ChangeNameOnBankAccount(string accountNumber, string newName, int userId)
    {
        return _BankAccountRepositories.ChangeNameOnBankAccount(accountNumber, newName, userId);
    }


}