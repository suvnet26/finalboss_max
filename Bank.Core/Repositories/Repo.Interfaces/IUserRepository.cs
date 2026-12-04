namespace Bank.Core.Repository;

using Bank.Core.Models;
public interface IUserRepository
{
    UserAccount? GetUserByPersonalNumber(string personalnumber);
    public AdminAccount? GetAdminByPersonalNumber(string personalnumber);
}