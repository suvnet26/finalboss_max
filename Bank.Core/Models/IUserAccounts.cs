namespace Bank.Core.Models;


public interface IUserAccounts
{
    int Id { get; }
    string FName { get; }
    string LName { get; }
    string PersonalNumber { get; }
    string Password { get; }
}