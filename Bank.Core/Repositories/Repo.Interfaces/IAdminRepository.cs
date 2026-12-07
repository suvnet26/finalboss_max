namespace Bank.Core.Repository;

using Bank.Core.Models;

public interface IAdminRepository
{
    (bool status, string message) LockAccount(BankAccount bankAccount);
    (bool status, string message) LockUserAccount(int bankAccountId);
    (bool status, string message) UnLockAccount(BankAccount account);
    IEnumerable<BankAccount> GetAllBankAccounts();
    IEnumerable<TransactionHistoryDto> GetHistoryOnAccountNumber(string accountNumber);
}