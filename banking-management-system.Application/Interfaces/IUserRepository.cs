using banking_management_system.Domain.Entities;

namespace banking_management_system.Infrastrucutre.Repositories;

public interface IUserRepository
{
    Task<(List<User> Items, int TotalCount)> GetUserListAsync(
        int pageNo,
        int pageSize);

    Task<User?> GetUserByCodeAsync(string userCode);

    Task<User> CreateUserAsync(User user);

    Task<User> UpdateUserAsync(User user);

    Task<bool> DeleteUserAsync(string userCode);
}
