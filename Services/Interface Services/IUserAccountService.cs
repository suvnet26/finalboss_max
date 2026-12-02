public interface IUserAccountService
{
    IEnumerable<UserAccount> GetAllUsers();
    bool AddMemberToAccount(int userId, string BankAccountNumber, string PersonalNumberToAdd);
}