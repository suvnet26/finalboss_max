namespace Bank.Core.Services;

using Bank.Core.Models;
using Bank.Core.Repository;
using BCrypt.Net;

public class AdminAuthService : IAuthService
{
    private readonly IAdminRepository _AdminRepository;
    private readonly IUserRepository _UserRepository;
    public AdminAuthService(IAdminRepository admin, IUserRepository user)
    {
        _AdminRepository = admin;
        _UserRepository = user;
    }
    public IUserAccounts? ActiveUser { get; private set; }
    public bool IsLoggedIn => ActiveUser != null;

    public bool IsAdmin => ActiveUser is AdminAccount;
    public (bool Success, string Message) AuthLogin(string personalnumber, string plainPassword)
    {
        IUserAccounts? user = _UserRepository.GetAdminByPersonalNumber(personalnumber);
        if (user == null || !BCrypt.Verify(plainPassword, user.Password))
        {
            return (false, "det fanns ingen med det lösenordet eller personnummret");
        }
        else if (user is not AdminAccount)
        {
            return (false, "det är inte ett admin konto");
        }
        else
        {
            ActiveUser = user;
            return (true, $"välkommen {ActiveUser.FName}");
        }
    }

    public void Logout()
    {
        ActiveUser = null;
    }

    (bool Success, string Message) IAuthService.AuthCreateAccount(string fname, string lname, string personalnumber, string password)
    {
        throw new NotImplementedException();
    }
}
