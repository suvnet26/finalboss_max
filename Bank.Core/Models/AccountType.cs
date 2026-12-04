namespace Bank.Core.Models;

public class AccountType
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Interest { get; set; }

    public AccountType()
    {

    }
    public AccountType(int id, string name, decimal interest)
    {
        Id = id;
        Name = name;
        Interest = interest;
    }

    public override string ToString()
    {
        return $"Typ: {Id}, Namn: {Name}, Ränta: {Interest}";
    }

}