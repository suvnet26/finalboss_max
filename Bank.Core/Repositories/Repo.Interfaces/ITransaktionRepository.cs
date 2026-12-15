namespace Bank.Core.Repository;

using Bank.Core.Models;
public interface ITransactionRepository
{
    (bool succes, string message, AutoGiro? autoGiro) AutoGiro(int userId, decimal amount, string fromAccount, string toAccount, DateTime dateTime, string? message);
}