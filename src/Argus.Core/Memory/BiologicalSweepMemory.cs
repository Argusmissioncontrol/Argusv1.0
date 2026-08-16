namespace Argus.Core.Memory;

/// <summary>
/// Semantic owner of the currently active Biological Sweep.
///
/// BSR-01 owns only whether a sweep is active and when it began.
///
/// This Memory deliberately does not own:
///
/// - biological body facts;
/// - biological signal counts;
/// - candidate rankings;
/// - CommanderObjective;
/// - route planning;
/// - ship capability;
/// - dialogue.
///
/// Later BSR slices may add additional earned Memory semantics without moving
/// biological World Knowledge into this component.
/// </summary>
public sealed class BiologicalSweepMemory
{
    public BiologicalSweep? ActiveSweep { get; private set; }


    /// <summary>
    /// Starts a new biological sweep.
    ///
    /// False means a sweep was already active.
    ///
    /// Repeating the start request is deliberately idempotent and does not
    /// replace the original StartedAtUtc value.
    /// </summary>
    public bool TryStart(
        DateTimeOffset startedAtUtc)
    {
        if (ActiveSweep is not null)
        {
            return false;
        }


        ActiveSweep =
            new BiologicalSweep(
                StartedAtUtc:
                    startedAtUtc.ToUniversalTime());


        return true;
    }


    internal static BiologicalSweepMemory Restore(
        BiologicalSweep? activeSweep)
    {
        var memory =
            new BiologicalSweepMemory();


        if (activeSweep is not null)
        {
            memory.ActiveSweep =
                new BiologicalSweep(
                    StartedAtUtc:
                        activeSweep
                            .StartedAtUtc
                            .ToUniversalTime());
        }


        return memory;
    }
}
