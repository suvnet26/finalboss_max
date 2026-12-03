namespace Models;

public interface IAdminRepository
{
    (bool status, string message) LockAccount(BankAccount bankAccount);
    IEnumerable<BankAccount> GetAllBankAccounts();
}