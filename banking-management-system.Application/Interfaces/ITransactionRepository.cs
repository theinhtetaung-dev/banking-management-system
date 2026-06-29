using banking_management_system.Application.DTOs.Account;
using banking_management_system.Application.DTOs.Transaction;
using banking_management_system.DataAccess.Models;
using banking_management_system.Domain.Entities;

namespace banking_management_system.Infrastrucutre.Repositories;

public interface ITransactionRepository
{
    Task<(List<TransactionHistory> Items, int TotalCount)> GetTransactionHistoryAsync(
        int pageNo,
        int pageSize);

    Task<(List<TransactionHistory> Items, int TotalCount)> GetTransactionHistoryWithDateAsync(
        DateTime? date,
        int pageNo,
        int pageSize);

    Task<(List<TransactionHistory> Items, int TotalCount)> GetTransactionHistoryDateRangeAsync(
        DateTime fromDate,
        DateTime toDate,
        int pageNo,
        int pageSize);

    Task<Account> DepositAsync(string accountNo, decimal amount);

    Task<Account> WithdrawAsync(string accountNo, decimal amount);

    Task<bool> TransferAsync(string fromAccountNo, string toAccountNo, decimal amount);

    Task<List<TblAccount>> GenerateAccountsAsync(int count, int year);
}
