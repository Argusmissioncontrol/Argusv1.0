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
    public CommanderState State =>
        _state;


    public CommanderBriefing Build(
        IEnumerable<string> journalLines)
    {
        _state =
            _reconstructor.Reconstruct(
                journalLines);


        // Operation SECOND CHANCE:
        //
        // Reconstruction owns the temporal truth that a Died event separates
        // current Commander-held biology from older journal history.
        //
        // Knowledge must therefore forget that volatile state before it gets
        // an opportunity to restore stale pre-death sampling progress.

        if (_reconstructor.VolatileExobiologyInvalidated)
        {
            _knowledge.InvalidateVolatileExobiology();
        }


        var projector =
            new CommanderBriefingProjector();


        var briefing =
            projector.Project(
                _state);


        _knowledge.PreserveAndRestore(
            _state);


        return briefing;
    }
}