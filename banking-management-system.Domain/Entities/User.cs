namespace banking_management_system.Domain.Entities;

public class User
{
    public int UserId { get; private set; }
    public string UserCode { get; private set; } = null!;
    public string UserName { get; private set; } = null!;
    public string FullName { get; private set; } = null!;
    public string MobileNo { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string Nrc { get; private set; } = null!;
    public string Address { get; private set; } = null!;
    public string? StateCode { get; private set; }
    public string? TownshipCode { get; private set; }
    public string? BranchCode { get; private set; }
    public string? CustomerId { get; private set; }

    private User() { }

    public User(
        string userName,
        string fullName,
        string mobileNo,
        string email,
        string nrc,
        string address,
        string? stateCode,
        string? townshipCode,
        string? branchCode)
    {
        if (string.IsNullOrWhiteSpace(userName))
            throw new Exception("UserName is required.");

        if (string.IsNullOrWhiteSpace(fullName))
            throw new Exception("FullName is required.");

        if (string.IsNullOrWhiteSpace(nrc))
            throw new Exception("Nrc is required.");

        UserName = userName;
        FullName = fullName;
        MobileNo = mobileNo;
        Email = email;
        Nrc = nrc;
        Address = address;
        StateCode = stateCode;
        TownshipCode = townshipCode;
        BranchCode = branchCode;
    }

    public void SetId(int userId)
    {
        UserId = userId;
    }

    public void SetUserCode(string userCode)
    {
        UserCode = userCode;
    }

    public void SetCustomerId(string? customerId)
    {
        CustomerId = customerId;
    }

    public void Update(
        string userName,
        string fullName,
        string mobileNo,
        string email,
        string nrc,
        string address,
        string? stateCode,
        string? townshipCode,
        string? branchCode)
    {
        if (string.IsNullOrWhiteSpace(userName))
            throw new Exception("UserName is required.");

        if (string.IsNullOrWhiteSpace(fullName))
            throw new Exception("FullName is required.");

        if (string.IsNullOrWhiteSpace(nrc))
            throw new Exception("Nrc is required.");

        UserName = userName;
        FullName = fullName;
        MobileNo = mobileNo;
        Email = email;
        Nrc = nrc;
        Address = address;
        StateCode = stateCode;
        TownshipCode = townshipCode;
        BranchCode = branchCode;
    }
}
