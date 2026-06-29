using DotNet8.BankingManagementSystem.Models;

namespace banking_management_system.Application.DTOs.AdminUser;

public class AdminUserListResponseModel
{
    public PageSettingModel? PageSetting { get; set; }
    public List<AdminUserResponseModel> Data { get; set; } = new();
}
