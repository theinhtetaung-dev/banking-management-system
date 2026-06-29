namespace banking_management_system.Application.DTOs.AdminUser;

public class AdminUserResponseModel
{
    public int AdminUserId { get; set; }
    public string AdminUserCode { get; set; } = null!;
    public string AdminUserName { get; set; } = null!;
    public string MobileNo { get; set; } = null!;
    public string UserRoleCode { get; set; } = null!;
}
