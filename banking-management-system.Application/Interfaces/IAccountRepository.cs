using banking_management_system.Application.DTOs.Account;
using banking_management_system.DataAccess.Models;
using banking_management_system.Domain.Entities;
using DotNet8.BankingManagementSystem.Models.Account;

namespace banking_management_system.Infrastrucutre.Repositories;

public interface IAccountRepository
{
    Task<List<Account>> GetAccountsAsync();

    Task<(List<Account> Items, int TotalAccountCount)> GetAccountListAsync(
        int pageNo,
        int pageSize);

    Task<Account?> GetAccountByNo(string accountNo);

    Task<Account> CreateAccountAsync(Account account);

    Task<Account> UpdateAccountAsync(Account account);

    Task<bool> DeleteAccountAsync(string accountNo);
}