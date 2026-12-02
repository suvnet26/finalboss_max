using Services;
using Repositories;
public class UserAccountService : IUserAccountService
{
    private readonly UserRepository _UserRepository;

    public UserAccountService(UserRepository userRepository)
    {
        _UserRepository = userRepository;
    }

    public bool AddMemberToAccount(int userId, string BankAccountNumber, string PersonalNumberToAdd)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<UserAccount> GetAllUsers()
    {
        var allUsers = _UserRepository.GetAllUsers();
        return allUsers;
    }
}