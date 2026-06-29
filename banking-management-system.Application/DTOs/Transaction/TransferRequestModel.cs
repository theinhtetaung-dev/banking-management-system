namespace banking_management_system.Application.DTOs.Transaction;

public class TransferRequestModel
{
    public string FromAccountNo { get; set; } = null!;
    public string ToAccountNo { get; set; } = null!;
    public decimal Amount { get; set; }
}
