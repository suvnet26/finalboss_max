using Services;
using Ui;

public class UserUi : BaseUi, IUserInterface
{
    private readonly IBankAccountService _bankAccountService;

    private readonly IAuthService _AuthService;
    public UserUi(IAuthService authService, IBankAccountService bankAccountService)
    {
        _AuthService = authService;
        _bankAccountService = bankAccountService;
    }
    public void run()
    {
        UserMenu();
    }


    public void UserMenu()
    {
        Console.Clear();
        while (_AuthService.IsLoggedIn)
        {
            System.Console.WriteLine("Hej vad vill du göra?");
            System.Console.WriteLine("1. Skapa ett bank konto");
            System.Console.WriteLine("2. Byta namn på konto");
            System.Console.WriteLine("3. Ta ut pengar från ett konto");
            System.Console.WriteLine("4. Lägga in pengar på ett konto");
            System.Console.WriteLine("5. Gör en överföring mellan konton");
            System.Console.WriteLine("6. se historik på ett konto");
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
                System.Console.WriteLine("vad vill du ha för typ av konto");
                ShowBankAccountTypes(_bankAccountService.GetAccountTypes());
                var isdigit = ReadNumericString(Console.ReadLine() ?? "");
                if (!isdigit.IsDigit)
                {
                    System.Console.WriteLine(isdigit.message);
                }
                if (isdigit.IsDigit)
                {
                    BankAccount? NewBankAccount =
                    _bankAccountService.CreateBankAccountService(isdigit.output!,
                    InputValidator("skriv namnet på ditt bank konto"),
                    _AuthService.ActiveUser!.Id);
                    System.Console.WriteLine($"ditt nya bank konto Namn: {NewBankAccount.Name} / KontoNmr: {NewBankAccount.AccountNumber} /  och är av typen {_bankAccountService.GetAccountTypeName(NewBankAccount.AccountTypeId)}");
                }
                break;
            case "2":
                System.Console.WriteLine("vilket konto vill du byta på");
                ShowAllBankAccounts(_AuthService.ActiveUser.Id);
                break;
            case "3":
                break;
            case "4":
                break;
            case "5":
                break;
            case "6":
                break;
            case "7":
                _AuthService.Logout();
                break;
        }
    }

    public void ShowBankAccountTypes(IEnumerable<AccountType> accountTypes)
    {
        foreach (AccountType types in accountTypes)
        {
            System.Console.WriteLine(types.ToString());
        }
    }

    public IEnumerable<BankAccount> ShowAllBankAccounts(int userId)
    {
        return _bankAccountService.GetBankAccounts(userId);
    }


}