namespace Ui;

using Bank.Core.Services;
using Bank.Core.Models;
using Bank.Core.Repository;

public class AdminUi : BaseUi, IUserInterface
{
    // Startar administratörens huvudmeny
    public void run()
    {
        AdminMenu();
    }
    private readonly IAdminService _AdminService;
    private readonly IAuthService _AuthService;
    private readonly ISupportTicketService _SupportTicketService;
    public AdminUi(IAuthService authService, IAdminService adminService, ISupportTicketService supportTicketService)
    {
        // Sparar injicerade tjänster för admin-, auth- och ärendehantering
        _AdminService = adminService;
        _AuthService = authService;
        _SupportTicketService = supportTicketService;
    }
    // Visar administratörsmenyn så länge en användare är inloggad
    public void AdminMenu()
    {
        Console.Clear();
        while (_AuthService.IsLoggedIn)
        {
            System.Console.WriteLine("Vad vill du göra?");
            System.Console.WriteLine("1. Gör en överföring");
            System.Console.WriteLine("2. Se historik på ett konto"); //klar 
            System.Console.WriteLine("3. Ta bort ett konto");
            System.Console.WriteLine("4. Öppna Support Ärendern");
            System.Console.WriteLine("5. Lås bank konto"); //klar
            System.Console.WriteLine("6. Lås upp bank konto"); // klar
            System.Console.WriteLine("7. Lås användarkonto"); //klar
            System.Console.WriteLine("8. Logga ut");
            // Validerar menyvalet innan det skickas till ChoiseUi
            var isdigit = ReadNumericString(Console.ReadLine() ?? "");
            System.Console.WriteLine(isdigit.message);
            if (isdigit.IsDigit)
            {
                Console.Clear();
                ChoiseUi(isdigit.output);
            }
        }
    }
    // Hanterar valt menyalternativ i adminmenyn
    public void ChoiseUi(string? input)
    {
        switch (input)
        {
            case "1":

                break;

            case "2":
                // Hämtar och visar transaktionshistorik för ett angivet bankkonto
                while (true)
                {
                    System.Console.WriteLine("vilket bankkonto vill du se historiken på?");
                    var accountNumber = ReadNumericStringAccountNumber(Console.ReadLine());
                    if (!accountNumber.isvalid)
                    {
                        System.Console.WriteLine(accountNumber.message);
                        continue;
                    }
                    ShowHistoryOnAccountNumberUi(accountNumber.output);
                    break;
                }
                break;

            case "3":

                break;

            case "4":
                // Öppnar menyn för supportärenden
                SupportArrends();
                break;
            case "5":
                // Låser ett angivet bankkonto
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
                // Låser upp ett angivet bankkonto
                while (true)
                {
                    System.Console.WriteLine("vilket bank konto vill du låsa upp? Ange bankkonto nummer");
                    var accountNumber = ReadNumericStringAccountNumber(Console.ReadLine());
                    if (!accountNumber.isvalid)
                    {
                        System.Console.WriteLine(accountNumber.message); continue;
                    }
                    var lockAccResult = _AdminService.UnLockAccount(accountNumber.output);
                    System.Console.WriteLine(lockAccResult.message);
                    break;
                }
                break;

            case "7":
                // Låser ett användarkonto baserat på personnummer
                while (true)
                {
                    System.Console.WriteLine("vilket användar konto vill du låsa?");
                    var personNmr = Validate_PersonalNumber_input(Console.ReadLine());
                    if (!personNmr.succes)
                    {
                        System.Console.WriteLine(personNmr.message);
                        continue;
                    }
                    else
                    {
                        var lockaAccountResult = _AdminService.LockUserAccount(personNmr.personnummer);
                        System.Console.WriteLine(lockaAccountResult.message);
                    }
                    break;
                }
                break;
            case "8":
                // Loggar ut aktuell administratör
                _AuthService.Logout();
                break;

        }
    }
    // Skriver ut transaktionshistorik för ett bankkonto
    public void ShowHistoryOnAccountNumberUi(string accountNumber)
    {
        List<TransactionHistoryDto> history = _AdminService.GetHistoryOnAccountNumber(accountNumber).ToList();
        if (history.Count == 0)
        {
            System.Console.WriteLine("det finns ingen transaktion att se");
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
    // Loopar menyn för supportärenden
    public void SupportArrends()
    {
        while (true)
        {
            Console.WriteLine("1. Se alla ärenden med status open");
            Console.WriteLine("2. Se alla ärenden som inte har en assigned admin");
            Console.WriteLine("3. ta på dig ett nytt ärende");
            Console.WriteLine("4. besvara ett pågående ärende");
            System.Console.WriteLine("4. Ändra status på ett ärende?");
            System.Console.WriteLine("5. Avsluta");
            SupportMenuChoice();
        }
    }
    // Hanterar val i supportärendemenyn
    public void SupportMenuChoice()
    {
        var choiceResult = ReadNumericString(Console.ReadLine());
        if (!choiceResult.IsDigit)
        {
            System.Console.WriteLine(choiceResult.message); return;
        }
        while (true)
        {
            switch (choiceResult.output)
            {

                case "1":
                    // Visar alla öppna ärenden
                    ShowOpenTickets();
                    break;
                case "2":
                    // Visar alla öppna ärenden utan tilldelad administratör
                    ShowUnAssignedTickets();
                    break;
                case "3":
                    // Tilldelar valt ärende till aktiv administratör
                    ShowUnAssignedTickets();
                    var ticketId = ReadNumericString(Console.ReadLine());
                    if (!ticketId.IsDigit)
                    {
                        System.Console.WriteLine(ticketId.message);
                        continue;
                    }
                    int ticketIdToInt = int.Parse(ticketId.output);
                    var result = _SupportTicketService.AssignTicketById(ticketIdToInt, _AuthService.ActiveUser.Id);
                    System.Console.WriteLine(result.message);
                    break;
                case "4":
                    // Visar konversation och skickar svar på ett tilldelat ärende
                    while (true)
                    {
                        if (!ShowAssignedTickets())
                        {
                            break;
                        }
                        var choocenTicket = ReadNumericString(Console.ReadLine());
                        if (!choocenTicket.IsDigit)
                        {
                            System.Console.WriteLine(choocenTicket.message);
                            break;
                        }
                        int supportTicketId = int.Parse(choocenTicket.output);
                        ShowConversation(supportTicketId);
                        var ticketresult = _SupportTicketService.CreateTicket(_AuthService.ActiveUser.Id, supportTicketId, InputValidator("Skriv In ditt meddelande"));
                        if (ticketresult is null)
                        {
                            System.Console.WriteLine("något gick snett");
                            break;
                        }
                        System.Console.WriteLine("du skickade iväg meddelandet");
                        break;
                    }
                    break;
                case "5":
                    break;
            }
            break;
        }
    }

    // Skriver ut öppna supportärenden
    private void ShowOpenTickets()
    {
        if (_SupportTicketService.GetOpenSupportTickets().ToList().Count == 0)
        {
            System.Console.WriteLine("det fanns inga Öppna tickets");
        }
        foreach (SupportTicket ticket in _SupportTicketService.GetOpenSupportTickets())
        {
            System.Console.WriteLine(ticket.ToString()); Thread.Sleep(200);
        }
    }
    // Skriver ut öppna supportärenden som saknar tilldelad admin
    private void ShowUnAssignedTickets()
    {
        if (_SupportTicketService.GetUnassignedOpenTickets().ToList().Count == 0)
        {
            System.Console.WriteLine("det fanns inga Öppna tickets att signa upp på");
        }
        foreach (SupportTicket ticket in _SupportTicketService.GetUnassignedOpenTickets())
        {
            System.Console.WriteLine(ticket.ToString()); Thread.Sleep(200);
        }
    }
    // Skriver ut ärenden tilldelade aktiv admin; returnerar false vid fel eller tom lista
    private bool ShowAssignedTickets()
    {
        var result = _SupportTicketService.GetAssignedTickets(_AuthService.ActiveUser.Id);
        if (!result.succes || result.supportTickets == null)
        {
            Console.WriteLine(result.message);
            return false;
        }
        else
        {
            foreach (SupportTicket? ticket in result.supportTickets)
            {
                System.Console.WriteLine(ticket.ToString());
                Thread.Sleep(200);
            }
            return true;
        }

    }
    // Skriver ut konversationen för ett ärende och kopplar meddelanden till användare eller admin
    public void ShowConversation(int supportTicketId)
    {
        var result = _SupportTicketService.GetConversationOnId(supportTicketId);

        if (result.ticket is null || result.user is null)
        {
            Console.WriteLine("Kunde inte hämta konversationen eller användaren.");
            return;
        }

        string userAccountName = $"{result.user.FName} {result.user.LName}".Trim();
        if (string.IsNullOrWhiteSpace(userAccountName))
        {
            userAccountName = "Okänd användare";
        }

        foreach (Ticket? t in result.ticket)
        {
            if (t is null)
            {
                continue;
            }

            if (t.AdminAccountId is null)
            {
                Console.WriteLine($"{userAccountName} - {t.Message}");
            }
            else
            {
                Console.WriteLine($"admin - {t.Message}");
            }
        }
    }
}