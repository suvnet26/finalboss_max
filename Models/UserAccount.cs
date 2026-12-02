using Ui;
public class UserAccount : BaseUi, IUserAccounts
{
    public int Id { get; set; }
    public string FName { get; set; }
    public string LName { get; set; }
    public string PersonalNumber { get; set; }
    public string Password { get; set; }
    public bool IsLocked { get; set; } = false;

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