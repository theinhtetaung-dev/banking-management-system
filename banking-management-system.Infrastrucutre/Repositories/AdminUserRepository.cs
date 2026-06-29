using banking_management_system.DataAccess.Models;
using banking_management_system.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace banking_management_system.Infrastrucutre.Repositories;

public class AdminUserRepository : IAdminUserRepository
{
    private readonly AppDbContext _dbContext;

    public AdminUserRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<AdminUser>> GetAdminUsersAsync()
    {
        var items = await _dbContext.TblAdminUsers
            .AsNoTracking()
            .OrderByDescending(x => x.AdminUserName)
            .ToListAsync();

        return items.Select(MapToDomain).ToList();
    }

    public async Task<(List<AdminUser> Items, int TotalCount)> GetAdminUserListAsync(
        int pageNo,
        int pageSize)
    {
        var query = _dbContext.TblAdminUsers.AsNoTracking();

        var count = await query.CountAsync();

        var items = await query
            .OrderByDescending(x => x.AdminUserName)
            .Skip((pageNo - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items.Select(MapToDomain).ToList(), count);
    }

    public async Task<AdminUser?> GetAdminUserByCodeAsync(string adminUserCode)
    {
        var item = await _dbContext.TblAdminUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.AdminUserCode == adminUserCode);

        return item is null ? null : MapToDomain(item);
    }

    public async Task<AdminUser> CreateAdminUserAsync(AdminUser adminUser)
    {
        var item = new TblAdminUser
        {
            AdminUserCode = adminUser.AdminUserCode,
            AdminUserName = adminUser.AdminUserName,
            MobileNo = adminUser.MobileNo,
            UserRoleCode = adminUser.UserRoleCode
        };

        await _dbContext.TblAdminUsers.AddAsync(item);
        await _dbContext.SaveChangesAsync();

        return MapToDomain(item);
    }

    public async Task<AdminUser> UpdateAdminUserAsync(AdminUser adminUser)
    {
        var item = await _dbContext.TblAdminUsers
            .FirstOrDefaultAsync(x => x.AdminUserCode == adminUser.AdminUserCode);

        item!.AdminUserName = adminUser.AdminUserName;
        item.MobileNo = adminUser.MobileNo;
        item.UserRoleCode = adminUser.UserRoleCode;

        _dbContext.TblAdminUsers.Update(item);
        await _dbContext.SaveChangesAsync();

        return MapToDomain(item);
    }

    public async Task<bool> DeleteAdminUserAsync(string adminUserCode)
    {
        var item = await _dbContext.TblAdminUsers
            .FirstOrDefaultAsync(x => x.AdminUserCode == adminUserCode);

        if (item is null)
            return false;

        _dbContext.TblAdminUsers.Remove(item);
        await _dbContext.SaveChangesAsync();

        return true;
    }

    private static AdminUser MapToDomain(TblAdminUser item)
    {
        var adminUser = new AdminUser(
            item.AdminUserCode,
            item.AdminUserName,
            item.MobileNo,
            item.UserRoleCode
        );

        adminUser.SetId(item.AdminUserId);

        return adminUser;
    }
}
