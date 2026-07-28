namespace Argus.Core;

public class CommanderState
{
    public CommanderStatus Status { get; set; } = CommanderStatus.Unknown;

    public string CurrentSystem { get; set; } = CommanderBriefing.Unknown;
    public CommanderActivity Activity { get; set; } = CommanderActivity.Unknown;
}
