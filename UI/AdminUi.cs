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
    // 1. gör överföring
    // 2. se historik på konto
    // 3. ta bort konto
    // 4. lägg till konto
    // 5. lås konto
    public void AdminMenu()
    {
        System.Console.WriteLine("Vad vill du göra?");
        System.Console.WriteLine("1. Gör en överföring");
        System.Console.WriteLine("2. Se historik på ett konto");
        System.Console.WriteLine("3. Ta bort ett konto");
        System.Console.WriteLine("4. lägg till konto");
        System.Console.WriteLine("5. Lås konto");
    }
}