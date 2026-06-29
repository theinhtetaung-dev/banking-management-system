using DotNet8.BankingManagementSystem.Models;

namespace banking_management_system.Application.DTOs.Transaction;

public class TransactionHistoryListResponseModel
{
    public PageSettingModel? PageSetting { get; set; }
    public List<TransactionHistoryResponseModel> Data { get; set; } = new();
}
