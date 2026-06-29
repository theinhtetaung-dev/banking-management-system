using DotNet8.BankingManagementSystem.Models;

namespace banking_management_system.Application.DTOs.Township;

public class TownshipListResponseModel
{
    public PageSettingModel? PageSetting { get; set; }
    public List<TownshipResponseModel> Data { get; set; } = new();
}
