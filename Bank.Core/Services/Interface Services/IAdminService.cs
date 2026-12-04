namespace Bank.Core.Services;

using Bank.Core.Models;
public interface IAdminService
{
    (bool status, string message) LockAccount(string accountNumber);
    IEnumerable<BankAccount?> GetAllBankAccounts();
}