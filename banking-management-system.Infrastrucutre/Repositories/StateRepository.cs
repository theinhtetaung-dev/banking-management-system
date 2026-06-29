using banking_management_system.DataAccess.Models;
using banking_management_system.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace banking_management_system.Infrastrucutre.Repositories;

public class StateRepository : IStateRepository
{
    private readonly AppDbContext _dbContext;

    public StateRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<State>> GetStatesAsync()
    {
        var items = await _dbContext.TblPlaceStates
            .AsNoTracking()
            .OrderBy(x => x.StateName)
            .ToListAsync();

        return items.Select(MapToDomain).ToList();
    }

    public async Task<(List<State> Items, int TotalCount)> GetStateListAsync(
        int pageNo,
        int pageSize)
    {
        var query = _dbContext.TblPlaceStates.AsNoTracking();

        var count = await query.CountAsync();

        var items = await query
            .OrderByDescending(x => x.StateId)
            .Skip((pageNo - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items.Select(MapToDomain).ToList(), count);
    }

    public async Task<State?> GetStateByCodeAsync(string stateCode)
    {
        var item = await _dbContext.TblPlaceStates
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.StateCode == stateCode);

        return item is null ? null : MapToDomain(item);
    }

    public async Task<State> CreateStateAsync(State state)
    {
        var item = new TblPlaceState
        {
            StateCode = state.StateCode,
            StateName = state.StateName
        };

        await _dbContext.TblPlaceStates.AddAsync(item);
        await _dbContext.SaveChangesAsync();

        return MapToDomain(item);
    }

    public async Task<State> UpdateStateAsync(State state)
    {
        var item = await _dbContext.TblPlaceStates
            .FirstOrDefaultAsync(x => x.StateCode == state.StateCode);

        item!.StateCode = state.StateCode;
        item.StateName = state.StateName;

        _dbContext.TblPlaceStates.Update(item);
        await _dbContext.SaveChangesAsync();

        return MapToDomain(item);
    }

    public async Task<bool> DeleteStateAsync(string stateCode)
    {
        var item = await _dbContext.TblPlaceStates
            .FirstOrDefaultAsync(x => x.StateCode == stateCode);

        if (item is null)
            return false;

        _dbContext.TblPlaceStates.Remove(item);
        await _dbContext.SaveChangesAsync();

        return true;
    }

    private static State MapToDomain(TblPlaceState item)
    {
        var state = new State(item.StateCode, item.StateName);
        state.SetId(item.StateId);
        return state;
    }
}
