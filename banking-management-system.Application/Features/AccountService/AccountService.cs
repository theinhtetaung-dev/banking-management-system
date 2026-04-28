using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using banking_management_system.Application.DTOs.Account;
using banking_management_system.Infrastrucutre.Repositories;
using DotNet8.BankingManagementSystem.Models;
using banking_management_system.Domain.Entities;
using DotNet8.BankingManagementSystem.Models.Account;
using banking_management_system.shared;

namespace banking_management_system.Application.Features.AccountService;

public class AccountService 
{
    private readonly IAccountRepository _accountRepository;

    public AccountService(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }

    public async Task<Result<List<AccountResponseModel>>> GetAccountsAsync()
    {
        try
        {
            var accounts = await _accountRepository.GetAccountsAsync();

            var response = accounts
                .Select(MapToResponseModel)
                .ToList();

            return Result<List<AccountResponseModel>>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<List<AccountResponseModel>>.SystemError(ex.Message);
        }
    }

    public async Task<Result<AccountListResponseModel>> GetAccountListAsync(
        int pageNo,
        int pageSize)
    {
        try
        {
            if (!pageNo.IsValidPageNo())
                return Result<AccountListResponseModel>.ValidationError("PageNo must be greater than zero.");

            if (pageSize.IsValidPageSize())
                return Result<AccountListResponseModel>.ValidationError("PageSize must be greater than zero.");

            var result = await _accountRepository.GetAccountListAsync(pageNo, pageSize);

            var pageCount = result.TotalAccountCount.CalculatePageCount(pageSize);

            var response = new AccountListResponseModel
            {
                PageSetting = new PageSettingModel(pageNo, pageSize, pageCount),
                Data = result.Items.Select(MapToResponseModel).ToList()
            };

            return Result<AccountListResponseModel>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<AccountListResponseModel>.SystemError(ex.Message);
        }
    }

    public async Task<Result<AccountResponseModel>> GetAccountByNo(string accountNo)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(accountNo))
                return Result<AccountResponseModel>.ValidationError("AccountNo is required.");

            var account = await _accountRepository.GetAccountByNo(accountNo);

            if (account is null)
                return Result<AccountResponseModel>.NotFound("Account not found.");

            return Result<AccountResponseModel>.Success(MapToResponseModel(account));
        }
        catch (Exception ex)
        {
            return Result<AccountResponseModel>.SystemError(ex.Message);
        }
    }

    public async Task<Result<AccountResponseModel>> CreateAccountAsync(
        AccountRequestModel requestModel)
    {
        try
        {
            var account = new Account(
                requestModel.CustomerCode,
                requestModel.CustomerName,
                requestModel.BranchCode,
                requestModel.Balance
            );

            var createdAccount = await _accountRepository.CreateAccountAsync(account);

            return Result<AccountResponseModel>.Success(
                MapToResponseModel(createdAccount),
                "Account created successfully.");
        }
        catch (Exception ex)
        {
            return Result<AccountResponseModel>.SystemError(ex.Message);
        }
    }

    public async Task<Result<AccountResponseModel>> UpdateAccountAsync(
        AccountUpdateRequestModel requestModel)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(requestModel.AccountNo))
                return Result<AccountResponseModel>.ValidationError("AccountNo is required.");

            var existingAccount = await _accountRepository.GetAccountByNo(requestModel.AccountNo);

            if (existingAccount is null)
                return Result<AccountResponseModel>.NotFound("Account not found.");

            existingAccount.Update(
                requestModel.CustomerCode,
                requestModel.CustomerName,
                requestModel.BranchCode,
                requestModel.Balance
            );

            var updatedAccount = await _accountRepository.UpdateAccountAsync(existingAccount);

            return Result<AccountResponseModel>.Success(
                MapToResponseModel(updatedAccount),
                "Account updated successfully.");
        }
        catch (Exception ex)
        {
            return Result<AccountResponseModel>.SystemError(ex.Message);
        }
    }

    public async Task<Result<AccountResponseModel>> DeleteAccountAsync(string accountNo)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(accountNo))
                return Result<AccountResponseModel>.ValidationError("AccountNo is required.");

            var existingAccount = await _accountRepository.GetAccountByNo(accountNo);
            if (existingAccount is null)
                return Result<AccountResponseModel>.NotFound("Account not found.");

            var isDeleted = await _accountRepository.DeleteAccountAsync(accountNo);

            if (!isDeleted)
                return Result<AccountResponseModel>.SystemError("Something Went Wrong");

            return Result<AccountResponseModel>.DeleteSuccess();
        }
        catch (Exception ex)
        {
            return Result<AccountResponseModel>.SystemError(ex.Message);
        }
    }

    private static AccountResponseModel MapToResponseModel(Account account)
    {
        return new AccountResponseModel
        {
            AccountId = account.AccountId,
            AccountNo = account.AccountNo,
            CustomerCode = account.CustomerCode,
            CustomerName = account.CustomerName,
            BranchCode = account.BranchCode,
            Balance = account.Balance
        };
    }
}