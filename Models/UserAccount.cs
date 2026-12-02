public class UserAccount : IUserAccounts
{
    public int Id { get; private set; }
    public string FName { get; private set; }
    public string LName { get; private set; }
    public string PersonalNumber { get; private set; }
    public string Password { get; private set; }
    public bool IsLocked { get; private set; } = false;

    public UserAccount(string fname, string lname, string personalnumber, string password)
    {
        FName = fname;
        LName = lname;
        PersonalNumber = personalnumber;
        Password = password;
    }

    // tom konstruktor för att underlätta för dapper
    public UserAccount()
    {

    }

}