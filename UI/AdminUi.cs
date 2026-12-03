using Services;
using Ui;

public class AdminUi : BaseUi, IUserInterface
{
    public void run()
    {
        AdminMenu();
    }
    private readonly IAuthService _AuthService;
    public AdminUi(IAuthService authService)
    {
        _AuthService = authService;
    }
    public void AdminMenu()
    {
        Console.Clear();
        while (_AuthService.IsLoggedIn)
        {
            System.Console.WriteLine("Vad vill du göra?");
            System.Console.WriteLine("1. Gör en överföring");
            System.Console.WriteLine("2. Se historik på ett konto");
            System.Console.WriteLine("3. Ta bort ett konto");
            System.Console.WriteLine("4. lägg till konto");
            System.Console.WriteLine("5. Lås konto");
            System.Console.WriteLine("6. Logga ut");
            var isdigit = ReadNumericString(Console.ReadLine() ?? "");
            System.Console.WriteLine(isdigit.message);
            if (isdigit.IsDigit)
            {
                Console.Clear();
                ChoiseUi(isdigit.output);
            }
        }
    }
    public void ChoiseUi(string? input)
    {
        switch (input)
        {
            case "1":

                break;

            case "2":

                break;

            case "3":

                break;

            case "4":

                break;

            case "5":

                break;

            case "6":
                _AuthService.Logout();
                break;

        }
    }
}