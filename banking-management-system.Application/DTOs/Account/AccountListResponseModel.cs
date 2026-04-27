using banking_management_system.Application.DTOs.Account;

namespace DotNet8.BankingManagementSystem.Models.Account;

public class AccountListResponseModel
{
    public PageSettingModel PageSetting { get; set; }
    public List<AccountResponseModel> Data { get; set; }
}