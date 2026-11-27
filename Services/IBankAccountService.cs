namespace Services;

public interface IBankAccountService
{
    IEnumerable<AccountType> GetAccountTypes();
}