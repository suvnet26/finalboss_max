namespace Ui;

using Bank.Core.Services;
using Bank.Core.Models;
using Bank.Core.Repository;

public class AdminUi : BaseUi, IUserInterface
{
    public void run()
    {
        AdminMenu();
    }
    private readonly IAdminService _AdminService;
    private readonly IAuthService _AuthService;
    public AdminUi(IAuthService authService, IAdminService adminService)
    {
        _AdminService = adminService;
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
            System.Console.WriteLine("5. Lås bank konto"); //klar
            System.Console.WriteLine("6. Lås användarkonto"); //påbörjad
            System.Console.WriteLine("7. Logga ut");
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
                while (true)
                {
                    System.Console.WriteLine("vilket bank konto vill du låsa? Ange bankkonto nummer");
                    var accountNumber = ReadNumericStringAccountNumber(Console.ReadLine());
                    if (!accountNumber.isvalid)
                    {
                        System.Console.WriteLine(accountNumber.message); continue;
                    }
                    var lockAccResult = _AdminService.LockAccount(accountNumber.output);
                    System.Console.WriteLine(lockAccResult.message);
                    break;
                }
                break;

            case "6":
                System.Console.WriteLine("vilket användar konto vill du låsa?");

                break;

            case "7":
                _AuthService.Logout();
                break;

        }
    }
}