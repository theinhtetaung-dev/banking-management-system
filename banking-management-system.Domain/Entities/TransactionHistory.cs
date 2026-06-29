namespace banking_management_system.Domain.Entities;

public class TransactionHistory
{
    public int TransactionHistoryId { get; private set; }
    public string FromAccountNo { get; private set; } = null!;
    public string ToAccountNo { get; private set; } = null!;
    public DateTime TransactionDate { get; private set; }
    public decimal Amount { get; private set; }
    public string AdminUserCode { get; private set; } = null!;
    public string TransactionType { get; private set; } = null!;

    private TransactionHistory() { }

    public TransactionHistory(
        string fromAccountNo,
        string toAccountNo,
        DateTime transactionDate,
        decimal amount,
        string adminUserCode,
        string transactionType)
    {
        if (string.IsNullOrWhiteSpace(fromAccountNo))
            throw new Exception("FromAccountNo is required.");

        if (string.IsNullOrWhiteSpace(toAccountNo))
            throw new Exception("ToAccountNo is required.");

        if (amount <= 0)
            throw new Exception("Amount must be greater than zero.");

        FromAccountNo = fromAccountNo;
        ToAccountNo = toAccountNo;
        TransactionDate = transactionDate;
        Amount = amount;
        AdminUserCode = adminUserCode;
        TransactionType = transactionType;
    }

    public void SetId(int transactionHistoryId)
    {
        TransactionHistoryId = transactionHistoryId;
    }
}
