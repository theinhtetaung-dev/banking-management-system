using banking_management_system.Application.DTOs.Account;
using banking_management_system.Application.DTOs.Transaction;
using banking_management_system.Domain.Entities;
using banking_management_system.Infrastrucutre.Repositories;
using banking_management_system.shared;
using banking_management_system.DataAccess.Models;
using DotNet8.BankingManagementSystem.Models;
using DotNet8.BankingManagementSystem.Models.Account;

namespace banking_management_system.Application.Features.Transcation;

public class TransactionService
{
    private readonly ITransactionRepository _transactionRepository;

    public TransactionService(ITransactionRepository transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    public async Task<Result<TransactionHistoryListResponseModel>> GetTransactionHistoryAsync(
        int pageNo,
        int pageSize)
    {
        try
        {
            if (!pageNo.IsValidPageNo())
                return Result<TransactionHistoryListResponseModel>.ValidationError("PageNo must be greater than zero.");

            if (!pageSize.IsValidPageSize())
                return Result<TransactionHistoryListResponseModel>.ValidationError("PageSize must be greater than zero.");

            var result = await _transactionRepository.GetTransactionHistoryAsync(pageNo, pageSize);

            var pageCount = result.TotalCount.CalculatePageCount(pageSize);

            var response = new TransactionHistoryListResponseModel
            {
                PageSetting = new PageSettingModel(pageNo, pageSize, pageCount),
                Data = result.Items.Select(MapToResponseModel).ToList()
            };

            return Result<TransactionHistoryListResponseModel>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<TransactionHistoryListResponseModel>.SystemError(ex.Message);
        }
    }

    public async Task<Result<TransactionHistoryListResponseModel>> GetTransactionHistoryWithDateAsync(
        DateTime? date,
        int pageNo,
        int pageSize)
    {
        try
        {
            if (!pageNo.IsValidPageNo())
                return Result<TransactionHistoryListResponseModel>.ValidationError("PageNo must be greater than zero.");

            if (!pageSize.IsValidPageSize())
                return Result<TransactionHistoryListResponseModel>.ValidationError("PageSize must be greater than zero.");

            var result = await _transactionRepository.GetTransactionHistoryWithDateAsync(date, pageNo, pageSize);

            var pageCount = result.TotalCount.CalculatePageCount(pageSize);

            var response = new TransactionHistoryListResponseModel
            {
                PageSetting = new PageSettingModel(pageNo, pageSize, pageCount),
                Data = result.Items.Select(MapToResponseModel).ToList()
            };

            return Result<TransactionHistoryListResponseModel>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<TransactionHistoryListResponseModel>.SystemError(ex.Message);
        }
    }

    public async Task<Result<TransactionHistoryListResponseModel>> GetTransactionHistoryDateRangeAsync(
        DateTime fromDate,
        DateTime toDate,
        int pageNo,
        int pageSize)
    {
        try
        {
            if (!pageNo.IsValidPageNo())
                return Result<TransactionHistoryListResponseModel>.ValidationError("PageNo must be greater than zero.");

            if (!pageSize.IsValidPageSize())
                return Result<TransactionHistoryListResponseModel>.ValidationError("PageSize must be greater than zero.");

            var result = await _transactionRepository.GetTransactionHistoryDateRangeAsync(
                fromDate, toDate, pageNo, pageSize);

            var pageCount = result.TotalCount.CalculatePageCount(pageSize);

            var response = new TransactionHistoryListResponseModel
            {
                PageSetting = new PageSettingModel(pageNo, pageSize, pageCount),
                Data = result.Items.Select(MapToResponseModel).ToList()
            };

            return Result<TransactionHistoryListResponseModel>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<TransactionHistoryListResponseModel>.SystemError(ex.Message);
        }
    }

    public async Task<Result<AccountResponseModel>> DepositAsync(TransactionRequestModel requestModel)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(requestModel.AccountNo))
                return Result<AccountResponseModel>.ValidationError("AccountNo is required.");

            if (requestModel.Amount <= 0)
                return Result<AccountResponseModel>.ValidationError("Amount must be greater than zero.");

            var account = await _transactionRepository.DepositAsync(requestModel.AccountNo, requestModel.Amount);

            return Result<AccountResponseModel>.Success(
                MapAccountToResponseModel(account),
                "Deposit successful.");
        }
        catch (Exception ex)
        {
            return Result<AccountResponseModel>.SystemError(ex.Message);
        }
    }

    public async Task<Result<AccountResponseModel>> WithdrawAsync(TransactionRequestModel requestModel)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(requestModel.AccountNo))
                return Result<AccountResponseModel>.ValidationError("AccountNo is required.");

            if (requestModel.Amount <= 0)
                return Result<AccountResponseModel>.ValidationError("Amount must be greater than zero.");

            var account = await _transactionRepository.WithdrawAsync(requestModel.AccountNo, requestModel.Amount);

            return Result<AccountResponseModel>.Success(
                MapAccountToResponseModel(account),
                "Withdrawal successful.");
        }
        catch (Exception ex)
        {
            return Result<AccountResponseModel>.SystemError(ex.Message);
        }
    }

    public async Task<Result<bool>> TransferAsync(TransferRequestModel requestModel)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(requestModel.FromAccountNo))
                return Result<bool>.ValidationError("FromAccountNo is required.");

            if (string.IsNullOrWhiteSpace(requestModel.ToAccountNo))
                return Result<bool>.ValidationError("ToAccountNo is required.");

            if (requestModel.Amount <= 0)
                return Result<bool>.ValidationError("Amount must be greater than zero.");

            var isSuccess = await _transactionRepository.TransferAsync(
                requestModel.FromAccountNo,
                requestModel.ToAccountNo,
                requestModel.Amount);

            if (!isSuccess)
                return Result<bool>.SystemError("Transfer failed.");

            return Result<bool>.Success(true, "Transfer successful.");
        }
        catch (Exception ex)
        {
            return Result<bool>.SystemError(ex.Message);
        }
    }

    public async Task<Result<List<TblAccount>>> GenerateAccountsAsync(int count, int year)
    {
        try
        {
            var accounts = await _transactionRepository.GenerateAccountsAsync(count, year);
            return Result<List<TblAccount>>.Success(accounts, $"{count} accounts generated successfully.");
        }
        catch (Exception ex)
        {
            return Result<List<TblAccount>>.SystemError(ex.Message);
        }
    }

    private static TransactionHistoryResponseModel MapToResponseModel(TransactionHistory history)
    {
        return new TransactionHistoryResponseModel
        {
            TransactionHistoryId = history.TransactionHistoryId,
            FromAccountNo = history.FromAccountNo,
            ToAccountNo = history.ToAccountNo,
            TransactionDate = history.TransactionDate,
            Amount = history.Amount,
            AdminUserCode = history.AdminUserCode,
            TransactionType = history.TransactionType
        };
    }

    private static AccountResponseModel MapAccountToResponseModel(Account account)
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
