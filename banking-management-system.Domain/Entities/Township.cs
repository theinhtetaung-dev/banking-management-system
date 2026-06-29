namespace banking_management_system.Domain.Entities;

public class Township
{
    public int TownshipId { get; private set; }
    public string TownshipCode { get; private set; } = null!;
    public string TownshipName { get; private set; } = null!;
    public string StateCode { get; private set; } = null!;

    private Township() { }

    public Township(string townshipCode, string townshipName, string stateCode)
    {
        if (string.IsNullOrWhiteSpace(townshipCode))
            throw new Exception("TownshipCode is required.");

        if (string.IsNullOrWhiteSpace(townshipName))
            throw new Exception("TownshipName is required.");

        if (string.IsNullOrWhiteSpace(stateCode))
            throw new Exception("StateCode is required.");

        TownshipCode = townshipCode;
        TownshipName = townshipName;
        StateCode = stateCode;
    }

    public void SetId(int townshipId)
    {
        TownshipId = townshipId;
    }

    public void Update(string townshipCode, string townshipName, string stateCode)
    {
        if (string.IsNullOrWhiteSpace(townshipCode))
            throw new Exception("TownshipCode is required.");

        if (string.IsNullOrWhiteSpace(townshipName))
            throw new Exception("TownshipName is required.");

        if (string.IsNullOrWhiteSpace(stateCode))
            throw new Exception("StateCode is required.");

        TownshipCode = townshipCode;
        TownshipName = townshipName;
        StateCode = stateCode;
    }
}
