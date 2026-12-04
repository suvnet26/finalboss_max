namespace Bank.Core.Services;

using Bank.Core.Models;
public interface IUserAccountService
{
    IEnumerable<UserAccount> GetAllUsers();
    (bool status, string message) AddMemberToAccount(int userId, string BankAccountNumber, int UserToAddId);
    (bool match, int id, string message) FindUserIdByPersonalNumber(string PersonalNumber, IEnumerable<UserAccount> userAccounts);
}