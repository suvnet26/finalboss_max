using Models;
using Ui;
string connectionString = DatabaseCfg.GetConnection();
UserRepository userRepository = new UserRepository(connectionString);
BankAccountRepositories bankAccountRepositories = new(connectionString);
IAuthService authService = new AuthService(userRepository);
BankAccountRepositories bankAccountRepositories1 = new BankAccountRepositories(connectionString);
IBankAccountService bankAccountService = new BankAccountService(bankAccountRepositories);
IAdminRepository adminRepository = new AdminRepository(connectionString);
IAdminService adminService = new AdminService(adminRepository);
IUserInterface adminui = new AdminUi(authService, adminService);
TransactionRepository transactionRepository = new(connectionString);
ITransactionService transactionService = new TransactionService(transactionRepository);
IUserAccountService userAccountService = new UserAccountService(userRepository);
IUserInterface userUi = new UserUi(authService, bankAccountService, transactionService, userAccountService);
IUserInterface startUi = new StartUi(authService, userUi, adminui);

startUi.run();
