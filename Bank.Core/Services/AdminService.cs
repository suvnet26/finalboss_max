namespace Bank.Core.Services;

using Bank.Core.Models;
using Bank.Core.Repository;
public class AdminService : IAdminService
{
    private readonly IAdminRepository _adminRepository;
    private readonly IUserRepository _UserRepository;
    public AdminService(IAdminRepository repository, UserRepository userRepository)
    {
        if (repository == null)
        {
            throw new NullReferenceException("måste vara ett giltigt repo");
        }
        _adminRepository = repository;
        if (userRepository == null)
        {
            throw new NullReferenceException("måste vara ett giltigt repo");
        }
        _UserRepository = userRepository;
    }

    public (bool status, string message) LockAccount(string accountNumber)
    {
        BankAccount? bankAccount = null;
        var bankAccounts = _adminRepository.GetAllBankAccounts();
        if (bankAccounts == null)
        {
            return (false, "det fanns inga konton");
        }
        foreach (BankAccount b in bankAccounts)
        {
            if (b.AccountNumber == accountNumber)
            {
                bankAccount = b; break;
            }
        }
        if (bankAccount == null)
        {
            return (false, "det fanns inget konto med det numret");
        }
        if (bankAccount.LockedByAdmin)
        {
            return (false, "kontot är redan låst");
        }
        return _adminRepository.LockAccount(bankAccount);
    }
    public IEnumerable<BankAccount?> GetAllBankAccounts()
    {
        return _adminRepository.GetAllBankAccounts();
    }
    public (bool status, string message) LockUserAccount(string personNmr)
    {
        UserAccount? account = _UserRepository.GetUserByPersonalNumber(personNmr);
        if (account is null)
        {
            return (false, "det fanns ingen registrerad användare med det personnumret");
        }
        return _adminRepository.LockUserAccount(account.Id);
    }
    public (bool status, string message) UnLockAccount(string accountNumber)
    {
        BankAccount? bankAccount = null;
        var bankAccounts = _adminRepository.GetAllBankAccounts();
        if (bankAccounts == null)
        {
            return (false, "det fanns inga konton");
        }
        foreach (BankAccount b in bankAccounts)
        {
            if (b.AccountNumber == accountNumber)
            {
                bankAccount = b; break;
            }
        }
        if (bankAccount == null)
        {
            return (false, "det fanns inget konto med det numret");
        }
        if (!bankAccount.LockedByAdmin)
        {
            return (false, "kontot är redan upplåst");
        }
        return _adminRepository.UnLockAccount(bankAccount);
    }
    public IEnumerable<TransactionHistoryDto> GetHistoryOnAccountNumber(string accountNumber)
    {
        return _adminRepository.GetHistoryOnAccountNumber(accountNumber).ToList();

    }
}