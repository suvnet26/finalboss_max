public class AdminService : IAdminService
{
    private readonly IAdminRepository _adminRepository;

    public AdminService(IAdminRepository repository)
    {
        if (repository == null)
        {
            throw new NullReferenceException("måste vara ett giltigt repo");
        }
        _adminRepository = repository;
    }
}