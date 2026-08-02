namespace Argus.Core;

public class CommanderBriefingService
{
    private CommanderState _state =
        new();

    private readonly CommanderKnowledge _knowledge =
        new();

    private readonly CommanderStateReconstructor _reconstructor =
        new();

    /// <summary>
    /// Operation STATE OWNERSHIP:
    ///
    /// Exposes the authoritative Commander state reconstructed by
    /// the most recent journal build.
    ///
    /// Consumers may observe this state but ownership remains with
    /// CommanderBriefingService.
    ///
    /// Cognition should reason from this authoritative state rather
    /// than reverse-engineering presentation values from
    /// CommanderBriefing.
    /// </summary>
    public CommanderState State => _state;

    public CommanderBriefing Build(
        IEnumerable<string> journalLines)
    {
        _state =
            _reconstructor.Reconstruct(
                journalLines);

        var projector =
            new CommanderBriefingProjector();

        var briefing =
            projector.Project(_state);

        _knowledge.PreserveAndRestore(_state);

        return briefing;
    }
}