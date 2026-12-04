namespace Ui;

using Bank.Core.Services;
using Bank.Core.Models;
using Bank.Core.Repository;

public class AdminStartUi : BaseUi, IUserInterface
{
    public AdminStartUi(IAuthService authService, IUserInterface adminUi)
    {
        _AdminUi = adminUi;
        _AuthService = authService;
    }
    public void run()
    {
        Menu();
    }
    public void Menu()
    {
        while (_AuthService.ActiveUser == null)
        {
            System.Console.WriteLine("Vill du logga in?");
            StartChoice(InputValidator("1. Logga in"));
        }
    }

    private readonly IAuthService _AuthService;
    private readonly IUserInterface _AdminUi;

    public void StartChoice(string input)
    {
        switch (input)
        {
            case "1":
                string personnummer = ReadValidPersonalNumber();
                string password = InputValidator("skriv in ditt lösenord");
                var LoginResult = _AuthService.AuthLogin(personnummer, password);
                System.Console.WriteLine(LoginResult.Message);
                if (!LoginResult.Success || !_AuthService.IsAdmin)
                {
                    return; // eller `continue;` om du har en inloggningsloop
                }
                _AdminUi.run();
                break;
            default: System.Console.WriteLine("ogiltigt alternativ"); break;
        }
    }

}