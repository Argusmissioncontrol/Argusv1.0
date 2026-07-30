namespace Argus.Core;
// Reserved for the future Context implementation.
//
// This class currently exists as a placeholder while the Brain is being
// aligned with the CARTOGRAPHER doctrine. Once State and Presentation are
// separated, Situation will evolve into the richer Context model that sits
// between the World Model and Communication.

public sealed class Situation
{
    public SituationType Type { get; set; }

    public CommanderBriefing Briefing { get; set; } = default!;
}