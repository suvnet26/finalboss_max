public interface IAdminRepository
{
    public IEnumerable<BankAccount> GetAllBankAccounts();
    (bool status, string message) LockAccount(BankAccount account);
}