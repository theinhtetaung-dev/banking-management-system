using banking_management_system.Domain.Entities;

namespace banking_management_system.Infrastrucutre.Repositories;

public interface IAdminUserRepository
{
    Task<List<AdminUser>> GetAdminUsersAsync();

    Task<(List<AdminUser> Items, int TotalCount)> GetAdminUserListAsync(
        int pageNo,
        int pageSize);

    Task<AdminUser?> GetAdminUserByCodeAsync(string adminUserCode);

    Task<AdminUser> CreateAdminUserAsync(AdminUser adminUser);

    Task<AdminUser> UpdateAdminUserAsync(AdminUser adminUser);

    Task<bool> DeleteAdminUserAsync(string adminUserCode);
}
