using DotNet8.BankingManagementSystem.Models;

namespace banking_management_system.Application.DTOs.User;

public class UserListResponseModel
{
    public PageSettingModel? PageSetting { get; set; }
    public List<UserResponseModel> Data { get; set; } = new();
}
