namespace banking_management_system.Application.DTOs.State;

public class StateResponseModel
{
    public int StateId { get; set; }
    public string StateCode { get; set; } = null!;
    public string StateName { get; set; } = null!;
}
