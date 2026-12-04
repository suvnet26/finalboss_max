namespace Bank.Core.Services;

using Bank.Core.Models;
using Bank.Core.Repository;
public class AdminService : IAdminService
{
    private readonly IAdminRepository _adminRepository;

    public AdminService(IAdminRepository repository)
    {
        if (repository == null)
        {
            throw new NullReferenceException("måste vara ett giltigt repo");
        }
        _adminRepository = repository;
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
}