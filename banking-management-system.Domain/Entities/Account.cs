using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace banking_management_system.Domain.Entities;
public class Account
{
    public int AccountId { get; private set; }
    public string? AccountNo { get; private set; }
    public string CustomerCode { get; private set; } = null!;
    public string? CustomerName { get; private set; }
    public string BranchCode { get; private set; } = null!;
    public decimal Balance { get; private set; }

    private Account() { }

    public Account(
        string customerCode,
        string? customerName,
        string branchCode,
        decimal balance)
    {
        if (string.IsNullOrWhiteSpace(customerCode))
            throw new Exception("Customer code is required.");

        if (string.IsNullOrWhiteSpace(branchCode))
            throw new Exception("Branch code is required.");

        if (balance < 0)
            throw new Exception("Balance cannot be negative.");

        CustomerCode = customerCode;
        CustomerName = customerName;
        BranchCode = branchCode;
        Balance = balance;
    }

    public void SetId(int accountId)
    {
        AccountId = accountId;
    }

    public void SetAccountNo(string? accountNo)
    {
        AccountNo = accountNo;
    }

    public void Update(string customerCode, string? customerName, string branchCode, decimal balance)
    {
        if (string.IsNullOrWhiteSpace(customerCode))
            throw new Exception("Customer code is required.");

        if (string.IsNullOrWhiteSpace(branchCode))
            throw new Exception("Branch code is required.");

        if (balance < 0)
            throw new Exception("Balance cannot be negative.");

        CustomerCode = customerCode;
        CustomerName = customerName;
        BranchCode = branchCode;
        Balance = balance;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new Exception("Deposit amount must be greater than zero.");

        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new Exception("Withdraw amount must be greater than zero.");

        if (amount > Balance)
            throw new Exception("Insufficient balance.");

        Balance -= amount;
    }
}