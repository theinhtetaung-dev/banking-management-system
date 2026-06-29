namespace banking_management_system.Domain.Entities;

public class State
{
    public int StateId { get; private set; }
    public string StateCode { get; private set; } = null!;
    public string StateName { get; private set; } = null!;

    private State() { }

    public State(string stateCode, string stateName)
    {
        if (string.IsNullOrWhiteSpace(stateCode))
            throw new Exception("StateCode is required.");

        if (string.IsNullOrWhiteSpace(stateName))
            throw new Exception("StateName is required.");

        StateCode = stateCode;
        StateName = stateName;
    }

    public void SetId(int stateId)
    {
        StateId = stateId;
    }

    public void Update(string stateCode, string stateName)
    {
        if (string.IsNullOrWhiteSpace(stateCode))
            throw new Exception("StateCode is required.");

        if (string.IsNullOrWhiteSpace(stateName))
            throw new Exception("StateName is required.");

        StateCode = stateCode;
        StateName = stateName;
    }
}
