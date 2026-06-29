namespace banking_management_system.Domain.Entities;

public class AdminUser
{
    public int AdminUserId { get; private set; }
    public string AdminUserCode { get; private set; } = null!;
    public string AdminUserName { get; private set; } = null!;
    public string MobileNo { get; private set; } = null!;
    public string UserRoleCode { get; private set; } = null!;

    private AdminUser() { }

    public AdminUser(
        string adminUserCode,
        string adminUserName,
        string mobileNo,
        string userRoleCode)
    {
        if (string.IsNullOrWhiteSpace(adminUserCode))
            throw new Exception("AdminUserCode is required.");

        if (string.IsNullOrWhiteSpace(adminUserName))
            throw new Exception("AdminUserName is required.");

        if (string.IsNullOrWhiteSpace(mobileNo))
            throw new Exception("MobileNo is required.");

        if (string.IsNullOrWhiteSpace(userRoleCode))
            throw new Exception("UserRoleCode is required.");

        AdminUserCode = adminUserCode;
        AdminUserName = adminUserName;
        MobileNo = mobileNo;
        UserRoleCode = userRoleCode;
    }

    public void SetId(int adminUserId)
    {
        AdminUserId = adminUserId;
    }

    public void Update(string adminUserName, string mobileNo, string userRoleCode)
    {
        if (string.IsNullOrWhiteSpace(adminUserName))
            throw new Exception("AdminUserName is required.");

        if (string.IsNullOrWhiteSpace(mobileNo))
            throw new Exception("MobileNo is required.");

        if (string.IsNullOrWhiteSpace(userRoleCode))
            throw new Exception("UserRoleCode is required.");

        AdminUserName = adminUserName;
        MobileNo = mobileNo;
        UserRoleCode = userRoleCode;
    }
}
