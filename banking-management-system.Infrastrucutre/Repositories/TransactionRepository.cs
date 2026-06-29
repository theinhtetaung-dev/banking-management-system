using banking_management_system.Application.DTOs.Account;
using banking_management_system.DataAccess.Models;
using banking_management_system.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace banking_management_system.Infrastrucutre.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly AppDbContext _dbContext;

    public TransactionRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<(List<TransactionHistory> Items, int TotalCount)> GetTransactionHistoryAsync(
        int pageNo,
        int pageSize)
    {
        var query = _dbContext.TblTransactionHistories.AsNoTracking();

        var count = await query.CountAsync();

        var items = await query
            .OrderByDescending(x => x.TransactionDate)
            .Skip((pageNo - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items.Select(MapToDomain).ToList(), count);
    }

    public async Task<(List<TransactionHistory> Items, int TotalCount)> GetTransactionHistoryWithDateAsync(
        DateTime? date,
        int pageNo,
        int pageSize)
    {
        var query = _dbContext.TblTransactionHistories.AsNoTracking();

        if (date.HasValue)
        {
            query = query.Where(x => x.TransactionDate.Date == date.Value.Date);
        }

        var count = await query.CountAsync();

        var items = await query
            .OrderByDescending(x => x.TransactionDate)
            .Skip((pageNo - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items.Select(MapToDomain).ToList(), count);
    }

    public async Task<(List<TransactionHistory> Items, int TotalCount)> GetTransactionHistoryDateRangeAsync(
        DateTime fromDate,
        DateTime toDate,
        int pageNo,
        int pageSize)
    {
        var query = _dbContext.TblTransactionHistories
            .AsNoTracking()
            .Where(x => x.TransactionDate >= fromDate && x.TransactionDate <= toDate);

        var count = await query.CountAsync();

        var items = await query
            .Skip((pageNo - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items.Select(MapToDomain).ToList(), count);
    }

    public async Task<Account> DepositAsync(string accountNo, decimal amount)
    {
        var item = await _dbContext.TblAccounts
            .FirstOrDefaultAsync(x => x.AccountNo == accountNo)
            ?? throw new Exception("Account not found.");

        var transaction = await _dbContext.Database.BeginTransactionAsync();
        try
        {
            item.Balance += amount;
            _dbContext.TblAccounts.Update(item);
            await _dbContext.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }

        return MapAccountToDomain(item);
    }

    public async Task<Account> WithdrawAsync(string accountNo, decimal amount)
    {
        var item = await _dbContext.TblAccounts
            .FirstOrDefaultAsync(x => x.AccountNo == accountNo)
            ?? throw new Exception("Account not found.");

        if (item.Balance < amount)
            throw new Exception("Insufficient balance.");

        var transaction = await _dbContext.Database.BeginTransactionAsync();
        try
        {
            item.Balance -= amount;
            _dbContext.TblAccounts.Update(item);
            await _dbContext.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }

        return MapAccountToDomain(item);
    }

    public async Task<bool> TransferAsync(string fromAccountNo, string toAccountNo, decimal amount)
    {
        var fromAccount = await _dbContext.TblAccounts
            .FirstOrDefaultAsync(x => x.AccountNo == fromAccountNo)
            ?? throw new Exception("From account not found.");

        var toAccount = await _dbContext.TblAccounts
            .FirstOrDefaultAsync(x => x.AccountNo == toAccountNo)
            ?? throw new Exception("To account not found.");

        if (fromAccount.Balance < amount)
            throw new Exception("Insufficient balance.");

        var transaction = await _dbContext.Database.BeginTransactionAsync();
        try
        {
            fromAccount.Balance -= amount;
            _dbContext.TblAccounts.Update(fromAccount);

            toAccount.Balance += amount;
            _dbContext.TblAccounts.Update(toAccount);

            var creditHistory = new TblTransactionHistory
            {
                FromAccountNo = fromAccount.AccountNo!,
                ToAccountNo = toAccount.AccountNo!,
                TransactionDate = DateTime.Now,
                Amount = amount,
                AdminUserCode = "Admin",
                TransactionType = "Credit"
            };

            var debitHistory = new TblTransactionHistory
            {
                FromAccountNo = fromAccount.AccountNo!,
                ToAccountNo = toAccount.AccountNo!,
                TransactionDate = DateTime.Now,
                Amount = amount,
                AdminUserCode = "Admin",
                TransactionType = "Debit"
            };

            await _dbContext.AddRangeAsync(debitHistory, creditHistory);
            await _dbContext.SaveChangesAsync();

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }

        return true;
    }

    public async Task<List<TblAccount>> GenerateAccountsAsync(int count, int year)
    {
        Random random = new Random();
        List<TblAccount> model = [];

        for (int i = 0; i < count; i++)
        {
            string customerCode = GenerateCustomerCode();
            string customerName = GenerateCustomerName();
            decimal balance = (decimal)(random.Next(10000000, 100000000));
            if (balance < 0) balance *= -1;
            int num = balance.ToString().Length == 8 ? 2 : 3;
            balance = Convert.ToDecimal(balance.ToString().Substring(0, num)) * 100000;

            TblAccount item = new TblAccount
            {
                CustomerName = customerName,
                CustomerCode = customerCode,
                Balance = balance
            };

            model.Add(item);
        }

        await _dbContext.TblAccounts.AddRangeAsync(model);
        await _dbContext.SaveChangesAsync();

        List<TblTransactionHistory> transactions = [];
        foreach (var item in model)
        {
            for (DateTime date = new DateTime(DateTime.Now.Year - year, 1, 1).Date;
                 date < DateTime.Now.Date;
                 date = date.AddDays(1))
            {
                string GetDifferentAccountNo(int currentAccountId)
                {
                    Random rnd = new Random();
                    int randomNumber;
                    do
                    {
                        randomNumber = rnd.Next(1, 100);
                    } while (randomNumber == currentAccountId);

                    return randomNumber.ToString("D6");
                }

                var fromAccountNo = GetDifferentAccountNo(item.AccountId);
                var toAccountNo = (Convert.ToInt32(fromAccountNo) + 1).ToString("D6");
                var amount = (decimal)random.NextDouble() * 1000000;

                transactions.Add(new TblTransactionHistory
                {
                    FromAccountNo = fromAccountNo,
                    ToAccountNo = toAccountNo,
                    TransactionDate = date,
                    Amount = amount,
                    AdminUserCode = "Admin",
                    TransactionType = "Credit"
                });

                transactions.Add(new TblTransactionHistory
                {
                    FromAccountNo = fromAccountNo,
                    ToAccountNo = toAccountNo,
                    TransactionDate = date,
                    Amount = amount,
                    AdminUserCode = "Admin",
                    TransactionType = "Debit"
                });
            }
        }

        await _dbContext.TblTransactionHistories.AddRangeAsync(transactions);
        await _dbContext.SaveChangesAsync();

        return model;
    }

    private string GenerateCustomerCode()
    {
        string randomNumber = new Random().Next(1000000, 9999999).ToString();
        return "C" + randomNumber;
    }

    private static string GenerateCustomerName()
    {
        string[] firstNames = ["John", "Alice", "Michael", "Emily", "David", "Sarah"];
        Random rand = new Random();
        return firstNames[rand.Next(firstNames.Length)];
    }

    private static TransactionHistory MapToDomain(TblTransactionHistory item)
    {
        var history = new TransactionHistory(
            item.FromAccountNo,
            item.ToAccountNo,
            item.TransactionDate,
            item.Amount,
            item.AdminUserCode,
            item.TransactionType
        );

        history.SetId(item.TransactionHistoryId);

        return history;
    }

    private static Account MapAccountToDomain(TblAccount item)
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
