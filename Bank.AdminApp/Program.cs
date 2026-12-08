using Bank.Core.Models;
using Bank.Core.Repository;
using Bank.Core.Services;
using Ui;

string connectionString = DatabaseCfg.GetConnection();
UserRepository userRepository = new(connectionString);
IAuthService authService = new AuthService(userRepository);
IAdminRepository adminRepository = new AdminRepository(connectionString);
IAdminService adminService = new AdminService(adminRepository, userRepository);
IAuthService adminauthservice = new AdminAuthService(adminRepository, userRepository);
ISupportTicketRepo supportTicketRepo = new SupportTicketRepo(connectionString);
ISupportTicketService supportTicketService = new SupportTicketService(supportTicketRepo);
IUserInterface adminUi = new AdminUi(adminauthservice, adminService, supportTicketService);
IUserInterface userUi = new AdminUi(authService, adminService, supportTicketService);
AdminStartUi startUi = new(adminauthservice, adminUi);
startUi.run();
