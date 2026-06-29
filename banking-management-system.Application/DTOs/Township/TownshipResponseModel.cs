namespace banking_management_system.Application.DTOs.Township;

public class TownshipResponseModel
{
    public int TownshipId { get; set; }
    public string TownshipCode { get; set; } = null!;
    public string TownshipName { get; set; } = null!;
    public string StateCode { get; set; } = null!;
}
