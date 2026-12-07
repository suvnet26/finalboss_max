namespace Bank.Core.Services;

using Bank.Core.Models;
public interface IAdminService
{
    (bool status, string message) LockAccount(string accountNumber);
    (bool status, string message) UnLockAccount(string accountNumber);
    IEnumerable<BankAccount?> GetAllBankAccounts();
    public (bool status, string message) LockUserAccount(string personNmr);
    IEnumerable<TransactionHistoryDto> GetHistoryOnAccountNumber(string accountNumber);
}