using DotNet8.BankingManagementSystem.Models;

namespace banking_management_system.Application.DTOs.State;

public class StateListResponseModel
{
    public PageSettingModel? PageSetting { get; set; }
    public List<StateResponseModel> Data { get; set; } = new();
}
