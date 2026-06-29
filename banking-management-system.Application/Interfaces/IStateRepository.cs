using banking_management_system.Domain.Entities;

namespace banking_management_system.Infrastrucutre.Repositories;

public interface IStateRepository
{
    Task<List<State>> GetStatesAsync();

    Task<(List<State> Items, int TotalCount)> GetStateListAsync(
        int pageNo,
        int pageSize);

    Task<State?> GetStateByCodeAsync(string stateCode);

    Task<State> CreateStateAsync(State state);

    Task<State> UpdateStateAsync(State state);

    Task<bool> DeleteStateAsync(string stateCode);
}
