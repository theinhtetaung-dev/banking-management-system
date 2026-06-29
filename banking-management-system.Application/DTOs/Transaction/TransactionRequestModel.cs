namespace banking_management_system.Application.DTOs.Transaction;

public class TransactionRequestModel
{
    public string AccountNo { get; set; } = null!;
    public decimal Amount { get; set; }
}
