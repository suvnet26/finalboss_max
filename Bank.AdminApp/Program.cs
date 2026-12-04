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
IUserInterface adminUi = new AdminUi(adminauthservice, adminService);
IUserInterface userUi = new AdminUi(authService, adminService);
AdminStartUi startUi = new(adminauthservice, adminUi);
startUi.run();
