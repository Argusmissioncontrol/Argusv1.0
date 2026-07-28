namespace Argus.Core.State;

public sealed class CommanderState
{
    public string CommanderName { get; private set; } = "Unknown";

    public string CurrentSystem { get; private set; } = "Unknown";

    public string CurrentBody { get; private set; } = "Unknown";

    public bool IsLanded { get; private set; }

    public DateTime LastUpdated { get; private set; } = DateTime.UtcNow;

    public void SetCommander(string commander)
    {
        CommanderName = commander;
        LastUpdated = DateTime.UtcNow;
    }

    public void EnterSystem(string system)
    {
        CurrentSystem = system;
    }

    public void EnterBody(string body)
    {
        CurrentBody = body;
    }

    public void SetLanded(bool landed)
    {
        IsLanded = landed;
    }
    public override string ToString()
    {
        return $"CMDR {CommanderName} | System: {CurrentSystem} | Body: {CurrentBody} | Landed: {IsLanded}";
    }
}