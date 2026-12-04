namespace Bank.Core.Models;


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
        if (string.IsNullOrWhiteSpace(fname) || !fname.Trim().All(char.IsLetter))
        {
            throw new ArgumentException("förnamnet får inte vara tomt och får bara vara bokstäver");
        }
        if (string.IsNullOrWhiteSpace(lname) || !lname.Trim().All(char.IsLetter))
        {
            throw new ArgumentException("efternamnet får inte vara tomt och får bara vara bokstäver");
        }


        if (string.IsNullOrWhiteSpace(personalnumber) || personalnumber.Length != 15)
        {
            throw new ArgumentException("Det måste vara 15 tecken");
        }
        if (personalnumber[4] != '-' || personalnumber[7] != '-' || personalnumber[10] != '-')
        {
            throw new ArgumentException("bindesstrecken måste sitta på rätt plats");
        }
        for (int i = 0; i < personalnumber.Length; i++)
        {
            if (i == 4 || i == 7 || i == 10)
                continue;
            if (!char.IsDigit(personalnumber[i]))
            {
                throw new ArgumentException("Alla andra tecken måste vara siffror");
            }
        }
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException("lösenordet kan inte vara tomt");
        }
        if (password.Length <= 5)
        {
            throw new ArgumentException("lösenordet måste vara större än 5 tecken");
        }
        if (IsLocked == true)
        {
            throw new Exception("ditt konto är låst");
        }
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