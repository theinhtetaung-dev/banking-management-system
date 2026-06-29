namespace banking_management_system.Application.DTOs.Transaction;

public class TransactionHistorySearchModel
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public string? TransactionType { get; set; }
    public bool IsAll { get; set; }
    public int PageNo { get; set; }
    public int PageSize { get; set; }
}
