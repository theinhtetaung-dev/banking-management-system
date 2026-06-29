using banking_management_system.DataAccess.Models;
using banking_management_system.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace banking_management_system.Infrastrucutre.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _dbContext;

    public UserRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<(List<User> Items, int TotalCount)> GetUserListAsync(
        int pageNo,
        int pageSize)
    {
        var query = _dbContext.TblUsers.AsNoTracking();

        var count = await query.CountAsync();

        var items = await query
            .OrderByDescending(x => x.UserId)
            .Skip((pageNo - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items.Select(MapToDomain).ToList(), count);
    }

    public async Task<User?> GetUserByCodeAsync(string userCode)
    {
        var item = await _dbContext.TblUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserCode == userCode);

        return item is null ? null : MapToDomain(item);
    }

    public async Task<User> CreateUserAsync(User user)
    {
        var userCode = GenerateUniqueUserCode();

        var item = new TblUser
        {
            UserCode = userCode,
            UserName = user.UserName,
            FullName = user.FullName,
            MobileNo = user.MobileNo,
            Email = user.Email,
            Nrc = user.Nrc,
            Address = user.Address,
            StateCode = user.StateCode ?? string.Empty,
            TownshipCode = user.TownshipCode ?? string.Empty,
            BranchCode = user.BranchCode ?? string.Empty
        };

        await _dbContext.TblUsers.AddAsync(item);
        await _dbContext.SaveChangesAsync();

        return MapToDomain(item);
    }

    public async Task<User> UpdateUserAsync(User user)
    {
        var item = await _dbContext.TblUsers
            .FirstOrDefaultAsync(x => x.UserCode == user.UserCode);

        item!.UserName = user.UserName;
        item.FullName = user.FullName;
        item.MobileNo = user.MobileNo;
        item.Email = user.Email;
        item.Nrc = user.Nrc;
        item.Address = user.Address;
        item.StateCode = user.StateCode ?? string.Empty;
        item.TownshipCode = user.TownshipCode ?? string.Empty;
        item.BranchCode = user.BranchCode ?? string.Empty;

        _dbContext.TblUsers.Update(item);
        await _dbContext.SaveChangesAsync();

        return MapToDomain(item);
    }

    public async Task<bool> DeleteUserAsync(string userCode)
    {
        var item = await _dbContext.TblUsers
            .FirstOrDefaultAsync(x => x.UserCode == userCode);

        if (item is null)
            return false;

        _dbContext.TblUsers.Remove(item);
        await _dbContext.SaveChangesAsync();

        return true;
    }

    private string GenerateUniqueUserCode()
    {
        string latestUserCode = "AB000";

        if (int.TryParse(latestUserCode.Substring(2), out int numericPart))
        {
            numericPart++;

            while (_dbContext.TblUsers.Any(x => x.UserCode == "AB" + numericPart.ToString("D3")))
            {
                numericPart++;
            }

            return "AB" + numericPart.ToString("D3");
        }

        return "AB001";
    }

    private static User MapToDomain(TblUser item)
    {
        var user = new User(
            item.UserName,
            item.FullName,
            item.MobileNo,
            item.Email,
            item.Nrc,
            item.Address,
            item.StateCode,
            item.TownshipCode,
            item.BranchCode
        );

        user.SetId(item.UserId);
        user.SetUserCode(item.UserCode);
        user.SetCustomerId(item.CustomerId);

        return user;
    }
}
