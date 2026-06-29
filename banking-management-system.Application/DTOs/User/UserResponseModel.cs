namespace banking_management_system.Application.DTOs.User;

public class UserResponseModel
{
    public int UserId { get; set; }
    public string UserCode { get; set; } = null!;
    public string UserName { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string? CustomerId { get; set; }
    public string MobileNo { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Nrc { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string? StateCode { get; set; }
    public string? TownshipCode { get; set; }
    public string? BranchCode { get; set; }
}
