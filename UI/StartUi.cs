using System.Data;
using System.Dynamic;
using System.Runtime.InteropServices;
using Services;
using Ui;

public class StartUi : BaseUi, IUserInterface
{
    public StartUi(IAuthService authService, IUserInterface userUi, IUserInterface adminUi)
    {
        _AuthService = authService;
        _UserUi = userUi;
        _AdminUi = adminUi;
    }
    public void run()
    {
        Menu();
    }
    public void Menu()
    {
        while (_AuthService.ActiveUser == null)
        {
            System.Console.WriteLine("Vill du skapa ett konto?");
            System.Console.WriteLine("Vill du logga in?");
            StartChoice(InputValidator("1: Skapa konto / 2: Logga in"));
        }
    }

    private readonly IAuthService _AuthService;
    private readonly IUserInterface _AdminUi;
    private readonly IUserInterface _UserUi;

    public void StartChoice(string input)
    {
        switch (input)
        {
            case "1":
                var CreateAccountResult = _AuthService.AuthCreateAccount(
                    InputValidator("skriv ditt förnamn"),
                    InputValidator("skriv ditt efternamn"),
                    ReadValidPersonalNumber("skriv ditt personnummer xxxx-xx-xx-xxxx"),
                    InputValidator("skriv ditt lösenord"));
                System.Console.WriteLine(CreateAccountResult.Message);
                if (CreateAccountResult.Success)
                {
                    OpenUi(_AuthService.ActiveUser).run();
                }
                break;
            case "2":
                string personnummer = ReadValidPersonalNumber();
                string password = InputValidator("skriv in ditt lösenord");
                var LoginResult = _AuthService.AuthLogin(personnummer, password);
                System.Console.WriteLine(LoginResult.Message);
                if (LoginResult.Success)
                {
                    OpenUi(_AuthService.ActiveUser).run();
                }
                break;
            default: System.Console.WriteLine("ogiltigt alternativ"); break;

        }
    }

    private IUserInterface OpenUi(IUserAccounts? userAccounts)
    {

        if (userAccounts is AdminAccount)
        {
            return _AdminUi;
        }
        return _UserUi;
    }

}