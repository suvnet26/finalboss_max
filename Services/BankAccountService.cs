namespace Services;

public class BankAccountService : IBankAccountService
{
    public BankAccountService(BankAccountRepositories bankAccountRepositoriy)
    {
        _BankAccountRepositories = bankAccountRepositoriy;
    }

    private readonly BankAccountRepositories _BankAccountRepositories;
    IEnumerable<AccountType> IBankAccountService.GetAccountTypes()
    {
        return _BankAccountRepositories.GetAccountTypes();
    }
}