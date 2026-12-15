namespace Ui;

using Bank.Core.Services;
using Bank.Core.Models;
using Bank.Core.Repository;
public class UserUi : BaseUi, IUserInterface
{
    // Tjänster för konton, transaktioner, användare och inloggning
    private readonly IBankAccountService _bankAccountService;
    private readonly ITransactionService _TransactionService;
    private readonly IUserAccountService _UserAccountService;
    private readonly IAuthService _AuthService;
    public UserUi
    (
        IAuthService authService, IBankAccountService bankAccountService,
        ITransactionService transactionService, IUserAccountService userAccountService)
    {
        _UserAccountService = userAccountService;
        _TransactionService = transactionService;
        _AuthService = authService;
        _bankAccountService = bankAccountService;
    }
    // Startar användarens huvudmeny
    public void run()
    {
        UserMenu();
    }


    // Visar huvudmenyn medan användaren är inloggad
    public void UserMenu()
    {
        Console.Clear();
        while (_AuthService.IsLoggedIn)
        {
            System.Console.WriteLine("Hej vad vill du göra?");
            System.Console.WriteLine("1. Skapa ett bank konto"); //klar
            System.Console.WriteLine("2. Byta namn på konto"); //klar
            System.Console.WriteLine("3. Ta ut pengar från ett konto"); //klar
            System.Console.WriteLine("4. Gör en överföring mellan konton"); //klar
            System.Console.WriteLine("5. se historik på konton"); // klar
            System.Console.WriteLine("6. Lägg till medlem till bank konto"); //klar
            System.Console.WriteLine("7. Logga ut"); // klar
            System.Console.WriteLine("8. Gör en automatisk överföring"); // klar

            // Kontrollerar att inmatningen är numerisk
            var isdigit = ReadNumericString(Console.ReadLine() ?? "");
            System.Console.WriteLine(isdigit.message);
            if (isdigit.IsDigit)
            {
                Console.Clear();
                ChoiseUi(isdigit.output);
            }
        }
    }

    // Hanterar valt menyalternativ
    public void ChoiseUi(string? input)
    {
        switch (input)
        {
            case "1":
                // Skapar ett nytt bankkonto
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
                // Byter namn på ett befintligt bankkonto
                Console.Clear();
                if (ShowAllBankAccounts(_AuthService.ActiveUser.Id) == false)
                {
                    break;
                }
                bool succes = false;
                while (succes == false)
                {
                    System.Console.WriteLine("vilket kontonummer vill du byta namnet på?");
                    var result = ReadNumericStringAccountNumber(Console.ReadLine());
                    if (result.isvalid)
                    {
                        BankAccount updatedAccount = _bankAccountService.ChangeNameOnBankAccount(result.output, InputValidator("vad vill du döpa det till?"), _AuthService.ActiveUser.Id);
                        if (updatedAccount == null)
                        {
                            System.Console.WriteLine("det fanns inget konto kopplat till det kontonumret");
                        }
                        else
                        {
                            succes = true;
                            System.Console.WriteLine($"du bytte namnet till {updatedAccount.Name} ");
                            break;
                        }
                    }
                    else System.Console.WriteLine(result.message);
                }
                break;
            case "3":
                // Gör ett uttag från ett bankkonto
                Console.Clear();
                while (true)
                {
                    if (ShowAllBankAccounts(_AuthService.ActiveUser.Id) == false)
                    {
                        break;
                    }
                    System.Console.WriteLine("vilket kontonummer vill du ta ut ifrån?");
                    var AccountNumber = ReadNumericStringAccountNumber(Console.ReadLine());
                    if (!AccountNumber.isvalid)
                    {
                        System.Console.WriteLine(AccountNumber.message);
                        break;
                    }
                    else
                    {
                        System.Console.WriteLine("hur mycket vill du ta ut?");
                        var resultamount = AmountCheck(Console.ReadLine());
                        if (!resultamount.isvalid)
                        {
                            System.Console.WriteLine(resultamount.message);
                            break;
                        }
                        var resultWithdraw = _TransactionService.WithDraw(_AuthService.ActiveUser.Id, resultamount.output, AccountNumber.output);
                        System.Console.WriteLine(resultWithdraw.message);
                        break;
                    }
                }
                break;
            case "4":
                // Överför pengar mellan konton
                while (true)
                {
                    if (ShowAllBankAccounts(_AuthService.ActiveUser.Id) == false)
                    {
                        break;
                    }
                    System.Console.WriteLine("vilket kontonummer vill du överföra ifrån?");
                    var fromAccountNumber = ReadNumericStringAccountNumber(Console.ReadLine());
                    if (!fromAccountNumber.isvalid)
                    {
                        System.Console.WriteLine(fromAccountNumber.message);
                        continue;
                    }
                    else
                    {
                        System.Console.WriteLine("hur mycket vill du överföra?");
                        var resultAmount = AmountCheck(Console.ReadLine());
                        if (!resultAmount.isvalid)
                        {
                            System.Console.WriteLine(resultAmount.message);
                            continue;
                        }
                        System.Console.WriteLine("vilket kontonummer vill du överföra till?");
                        var toAccountNumber = ReadNumericStringAccountNumber(Console.ReadLine());
                        if (!toAccountNumber.isvalid)
                        {
                            System.Console.WriteLine(toAccountNumber.message);
                            continue;
                        }
                        var resultTransaction = _TransactionService.InternalTransaction(_AuthService.ActiveUser.Id, resultAmount.output, fromAccountNumber.output, toAccountNumber.output);
                        System.Console.WriteLine(resultTransaction.message);
                        break;

                    }
                }
                break;
            case "5":
                // Visar transaktionshistorik
                ShowHistoryOnAllAccounts(_AuthService.ActiveUser.Id);
                break;
            case "6":
                // Lägger till en medlem till ett bankkonto via personnummer
                while (true)
                {
                    if (ShowAllBankAccounts(_AuthService.ActiveUser.Id) == false)
                    {
                        System.Console.WriteLine("du har inget registrerat konto"); break;
                    }
                    System.Console.WriteLine("vilket kontonummer vill du lägga till medlemmen på?");
                    var toAccountNumber = ReadNumericStringAccountNumber(Console.ReadLine());
                    if (!toAccountNumber.isvalid)
                    {
                        System.Console.WriteLine(toAccountNumber.message); continue;
                    }
                    System.Console.WriteLine("skriv in personnummret på personen du vill lägga till");
                    var personnummer = Validate_PersonalNumber_input(Console.ReadLine());
                    if (!personnummer.succes)
                    {
                        System.Console.WriteLine(personnummer.message); continue;
                    }
                    var match = _UserAccountService.FindUserIdByPersonalNumber(personnummer.personnummer, _UserAccountService.GetAllUsers());
                    if (!match.match)
                    {
                        System.Console.WriteLine(match.message); continue;
                    }

                    var result = _UserAccountService.AddMemberToAccount(_AuthService.ActiveUser.Id, toAccountNumber.output, match.id);
                    System.Console.WriteLine(result.message); break;
                }
                break;
            case "7":
                // Loggar ut användaren
                _AuthService.Logout();
                break;
            case "8":
                while (true)
                {
                    var dateResult = ValidateDateTimeInput("när ska överföringen ske / xxxx-xx-xx?");
                    if (!dateResult.isValid)
                    {
                        System.Console.WriteLine(dateResult.message);
                        break;
                    }
                    System.Console.WriteLine("hur mycket vill du överföra?");
                    var resultAmount = AmountCheck(Console.ReadLine());
                    if (!resultAmount.isvalid)
                    {
                        System.Console.WriteLine(resultAmount.message);
                        continue;
                    }
                    if (ShowAllBankAccounts(_AuthService.ActiveUser.Id) == false)
                    {
                        System.Console.WriteLine("du har inget registrerat konto"); break;
                    }
                    System.Console.WriteLine("från vilket konto skall pengarna dras?");
                    var fromAccountNumber = ReadNumericStringAccountNumber(Console.ReadLine());
                    if (!fromAccountNumber.isvalid)
                    {
                        System.Console.WriteLine(fromAccountNumber.message); continue;
                    }
                    System.Console.WriteLine("till vilket konto?");
                    var toAccountNumber = ReadNumericStringAccountNumber(Console.ReadLine());
                    if (!toAccountNumber.isvalid)
                    {
                        System.Console.WriteLine(toAccountNumber.message); continue;
                    }
                    string message = InputValidator("skriv ett meddelande om du vill");
                    _TransactionService.AutoGiro
                    (
                        _AuthService.ActiveUser.Id,
                        resultAmount.output,
                        fromAccountNumber.output,
                        toAccountNumber.output,
                        dateResult.output,
                        message
                    );
                    break;
                }
                break;
        }
    }
    // Skriver ut tillgängliga kontotyper
    public void ShowBankAccountTypes(IEnumerable<AccountType> accountTypes)
    {
        foreach (AccountType types in accountTypes)
        {
            System.Console.WriteLine(types.ToString());
        }
    }

    // Skriver ut användarens konton; returnerar false om inga konton finns
    public bool ShowAllBankAccounts(int userId)
    {
        List<BankAccount> bankAccounts = _bankAccountService.GetBankAccounts(userId).ToList();
        if (!bankAccounts.Any())
        {
            System.Console.WriteLine("Du har inga registrerade bankkonton");
            return false;
        }
        for (int i = 0; i < bankAccounts.Count(); i++)
        {
            Thread.Sleep(500);
            string? accountType = _bankAccountService.GetAccountTypeName(bankAccounts[i].AccountTypeId);
            System.Console.WriteLine($"{i + 1}. {bankAccounts[i].Name} ({accountType}) - Kontonr: {bankAccounts[i].AccountNumber} | Saldo: {bankAccounts[i].Balance} kr");
        }
        return true;
    }

    // Skriver ut transaktionshistorik för användarens konton
    public void ShowHistoryOnAllAccounts(int userId)
    {
        List<TransactionHistoryDto> history = _TransactionService.GetTransactionHistory(userId);
        if (history.Count == 0)
        {
            System.Console.WriteLine("du har ingen transaktion att se");
            return;
        }
        else
        {
            System.Console.WriteLine("Transaktions Historik");
            foreach (TransactionHistoryDto item in history)
            { // Coalscale, om något till vänster är null testa höger om båda är null ta det längst till höger.
                string from = item.FromAccountName ?? item.ExternalAccount ?? "Kontantinsättning";
                string to = item.ToAccountName ?? item.ExternalAccount ?? "Kontantuttag";
                string message = item.Message ?? "-";
                Console.WriteLine($"{item.TransactionTimeStamp} / {from} -> {to} / Belopp: {item.Amount} kr / Meddelande: {message} / pengar på kontot vid transaktion = {item.BalanceAtTransaction}");
            }
        }
    }

}