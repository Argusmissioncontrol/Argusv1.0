namespace Argus.Core;

public sealed class Situation
{
    public SituationType Type { get; set; }

    public CommanderBriefing Briefing { get; set; } = default!;
}