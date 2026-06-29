using banking_management_system.Domain.Entities;

namespace banking_management_system.Infrastrucutre.Repositories;

public interface ITownshipRepository
{
    Task<(List<Township> Items, int TotalCount)> GetTownshipListAsync(
        int pageNo,
        int pageSize);

    Task<Township?> GetTownshipByCodeAsync(string townshipCode);

    Task<List<Township>> GetTownshipsByStateCodeAsync(string stateCode);

    Task<Township> CreateTownshipAsync(Township township);

    Task<Township> UpdateTownshipAsync(Township township);

    Task<bool> DeleteTownshipAsync(string townshipCode);
}
