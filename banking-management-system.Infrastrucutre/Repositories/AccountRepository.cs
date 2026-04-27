using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using banking_management_system.Application.DTOs.Account;
using banking_management_system.DataAccess.Models;
using DotNet8.BankingManagementSystem.Models;
using DotNet8.BankingManagementSystem.Models.Account;
using Microsoft.EntityFrameworkCore;

namespace banking_management_system.Infrastrucutre.Repositories;

public class AccountRepository
{
    private readonly AppDbContext _dbContext;

    public AccountRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<AccountListResponseModel> GetAccountsAsync()
    {
        var query = _dbContext.TblAccounts.AsNoTracking();
        var result = await query.OrderBy(x => x.AccountId).ToListAsync();
        var lst = result.Select( x => new AccountResponseModel
        {
            AccountId = x.AccountId,
            AccountNo = x.AccountNo,
            CustomerCode = x.CustomerCode,
            CustomerName = x.CustomerName,
            Balance = x.Balance,
            BranchCode = x.BranchCode,
        }).ToList();

        return new AccountListResponseModel
        {
            Data = lst,
        };
    }

    public async Task<AccountListResponseModel> GetAccountListAsync(int pageNo = 1 , int pageSize = 20 )
    {
        var query = _dbContext.TblAccounts.AsNoTracking();
        var result = await query
            .OrderByDescending(x => x.AccountId)
            .Skip((pageNo - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        var count = await query.CountAsync();
        int pageCount = count / pageSize;
        if (count % pageSize > 0) pageCount++;

        var lst = result.Select ( x => new AccountResponseModel
        {
            AccountId =x.AccountId,
            AccountNo = x.AccountNo,
            CustomerCode = x.CustomerCode,
            CustomerName = x.CustomerName,
            Balance  = x.Balance,
            BranchCode = x.BranchCode,
        } ).ToList();

        return new AccountListResponseModel
        {
            Data = lst,
            PageSetting = new PageSettingModel(pageNo, pageSize, pageCount)
        };
       
    }

    public async Task<AccountResponseModel> GetAccountByNo(string accountNo)
    {
        var query = _dbContext.TblAccounts.AsNoTracking();
        var item = await query.FirstOrDefaultAsync(x => x.AccountNo == accountNo);
        return new AccountResponseModel
        {
            AccountId = item.AccountId,
            AccountNo = item.AccountNo,
            CustomerCode = item.CustomerCode,
            CustomerName = item.CustomerName,
            Balance = item.Balance,
            BranchCode = item.BranchCode,
        };
    }

    public async Task<AccountResponseModel> CreateAccountAsync(AccountRequestModel requestModel)
    {
        var item = new TblAccount
        {
            CustomerCode = requestModel.CustomerCode,
            CustomerName = requestModel.CustomerName,
            Balance = requestModel.Balance,
            BranchCode = requestModel.BranchCode,
        };
        await _dbContext.TblAccounts.AddAsync(item);
        _dbContext.SaveChanges();

        return new AccountResponseModel
        {
            AccountId = item.AccountId,
            AccountNo = item.AccountNo,
            CustomerCode = item.CustomerCode,
            CustomerName = item.CustomerName,
            Balance = item.Balance,
            BranchCode = item.BranchCode,
        };

    }



}
