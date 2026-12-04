namespace Bank.Core.Services;

using Bank.Core.Models;
using Bank.Core.Repository;
public class UserAccountService : IUserAccountService
{
    private readonly UserRepository _UserRepository;

    public UserAccountService(UserRepository userRepository)
    {
        _UserRepository = userRepository;
    }

    public (bool status, string message) AddMemberToAccount(int userId, string BankAccountNumber, int UserToAddId)
    {
        return _UserRepository.AddMemberToAccount(userId, BankAccountNumber, UserToAddId);
    }

    public IEnumerable<UserAccount> GetAllUsers()
    {
        var allUsers = _UserRepository.GetAllUsers();
        return allUsers;
    }
    public (bool match, int id, string message) FindUserIdByPersonalNumber(string PersonalNumber, IEnumerable<UserAccount> userAccounts)
    {
        foreach (UserAccount user in userAccounts)
        {
            if (user.PersonalNumber == PersonalNumber)
            {
                return (true, user.Id, "lyckades");
            }
        }
        return (false, 0, "det fanns ingen användare med det personnumret");
    }
}