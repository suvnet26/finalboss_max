namespace Bank.Core.Repository;

using Bank.Core.Models;

public interface IAdminRepository
{
    (bool status, string message) LockAccount(BankAccount bankAccount);
    IEnumerable<BankAccount> GetAllBankAccounts();
}