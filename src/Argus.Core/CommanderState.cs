namespace Argus.Core;

public class CommanderState
{
    public CommanderStatus Status { get; set; } = CommanderStatus.Unknown;

    public string CurrentSystem { get; set; } = CommanderBriefing.Unknown;

    public CommanderActivity Activity { get; set; } = CommanderActivity.Unknown;

    public DateTime LastUpdated { get; private set; } = DateTime.UtcNow;

    public void SetStatus(CommanderStatus status)
    {
        Status = status;
        LastUpdated = DateTime.UtcNow;
    }

    public void SetCurrentSystem(string system)
    {
        CurrentSystem = string.IsNullOrWhiteSpace(system)
            ? CommanderBriefing.Unknown
            : system;

        LastUpdated = DateTime.UtcNow;
    }

    public void SetActivity(CommanderActivity activity)
    {
        Activity = activity;
        LastUpdated = DateTime.UtcNow;
    }
}