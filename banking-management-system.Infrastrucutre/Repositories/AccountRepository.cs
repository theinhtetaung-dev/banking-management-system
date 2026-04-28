using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using banking_management_system.Application.DTOs.Account;
using banking_management_system.DataAccess.Models;
using banking_management_system.Domain.Entities;
using DotNet8.BankingManagementSystem.Models;
using DotNet8.BankingManagementSystem.Models.Account;
using Microsoft.EntityFrameworkCore;

namespace banking_management_system.Infrastrucutre.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly AppDbContext _dbContext;

    public AccountRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<Account>> GetAccountsAsync()
    {
        var items = await _dbContext.TblAccounts
            .AsNoTracking()
            .OrderBy(x => x.AccountId)
            .ToListAsync();

        return items.Select(MapToDomain).ToList();
    }

    public async Task<(List<Account> Items, int TotalAccountCount)> GetAccountListAsync(
        int pageNo,
        int pageSize)
    {
        var query = _dbContext.TblAccounts.AsNoTracking();

        var count = await query.CountAsync();

        var items = await query
            .OrderByDescending(x => x.AccountId)
            .Skip((pageNo - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items.Select(MapToDomain).ToList(), count);
    }

    public async Task<Account?> GetAccountByNo(string accountNo)
    {
        var item = await _dbContext.TblAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.AccountNo == accountNo);

        return item is null ? null : MapToDomain(item);
    }

    public async Task<Account> CreateAccountAsync(Account account)
    {
        var item = new TblAccount
        {
            CustomerCode = account.CustomerCode,
            CustomerName = account.CustomerName,
            BranchCode = account.BranchCode,
            Balance = account.Balance
        };

        await _dbContext.TblAccounts.AddAsync(item);
        await _dbContext.SaveChangesAsync();

        return MapToDomain(item);
    }

    public async Task<Account> UpdateAccountAsync(Account account)
    {
        var item = await _dbContext.TblAccounts
            .FirstOrDefaultAsync(x => x.AccountNo == account.AccountNo);

        item.CustomerCode = account.CustomerCode;
        item.CustomerName = account.CustomerName;
        item.BranchCode = account.BranchCode;
        item.Balance = account.Balance;

        await _dbContext.SaveChangesAsync();

        return MapToDomain(item);
    }

    public async Task<bool> DeleteAccountAsync(string accountNo)
    {
        var item = await _dbContext.TblAccounts
            .FirstOrDefaultAsync(x => x.AccountNo == accountNo);

        if (item is null)
            return false;

        _dbContext.TblAccounts.Remove(item);
        await _dbContext.SaveChangesAsync();

        return true;
    }

    private static Account MapToDomain(TblAccount item)
    {
        var account = new Account(
            item.CustomerCode,
            item.CustomerName,
            item.BranchCode,
            item.Balance
        );

        account.SetId(item.AccountId);
        account.SetAccountNo(item.AccountNo);

        return account;
    }
}