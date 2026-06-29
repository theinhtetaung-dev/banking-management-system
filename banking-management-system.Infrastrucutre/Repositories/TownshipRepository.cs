using banking_management_system.DataAccess.Models;
using banking_management_system.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace banking_management_system.Infrastrucutre.Repositories;

public class TownshipRepository : ITownshipRepository
{
    private readonly AppDbContext _dbContext;

    public TownshipRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<(List<Township> Items, int TotalCount)> GetTownshipListAsync(
        int pageNo,
        int pageSize)
    {
        var query = _dbContext.TblPlaceTownships.AsNoTracking();

        var count = await query.CountAsync();

        var items = await query
            .OrderByDescending(x => x.TownshipId)
            .Skip((pageNo - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items.Select(MapToDomain).ToList(), count);
    }

    public async Task<Township?> GetTownshipByCodeAsync(string townshipCode)
    {
        var item = await _dbContext.TblPlaceTownships
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.TownshipCode == townshipCode);

        return item is null ? null : MapToDomain(item);
    }

    public async Task<List<Township>> GetTownshipsByStateCodeAsync(string stateCode)
    {
        var items = await _dbContext.TblPlaceTownships
            .AsNoTracking()
            .Where(x => x.StateCode == stateCode)
            .ToListAsync();

        return items.Select(MapToDomain).ToList();
    }

    public async Task<Township> CreateTownshipAsync(Township township)
    {
        var item = new TblPlaceTownship
        {
            TownshipCode = township.TownshipCode,
            TownshipName = township.TownshipName,
            StateCode = township.StateCode
        };

        await _dbContext.TblPlaceTownships.AddAsync(item);
        await _dbContext.SaveChangesAsync();

        return MapToDomain(item);
    }

    public async Task<Township> UpdateTownshipAsync(Township township)
    {
        var item = await _dbContext.TblPlaceTownships
            .FirstOrDefaultAsync(x => x.TownshipCode == township.TownshipCode);

        item!.TownshipCode = township.TownshipCode;
        item.TownshipName = township.TownshipName;
        item.StateCode = township.StateCode;

        _dbContext.TblPlaceTownships.Update(item);
        await _dbContext.SaveChangesAsync();

        return MapToDomain(item);
    }

    public async Task<bool> DeleteTownshipAsync(string townshipCode)
    {
        var item = await _dbContext.TblPlaceTownships
            .FirstOrDefaultAsync(x => x.TownshipCode == townshipCode);

        if (item is null)
            return false;

        _dbContext.TblPlaceTownships.Remove(item);
        await _dbContext.SaveChangesAsync();

        return true;
    }

    private static Township MapToDomain(TblPlaceTownship item)
    {
        var township = new Township(item.TownshipCode, item.TownshipName, item.StateCode);
        township.SetId(item.TownshipId);
        return township;
    }
}
