namespace Argus.Core.Memory;

/// <summary>
/// Coordinates semantic Biological Sweep Memory with durable storage.
///
/// BiologicalSweepMemory owns semantic state.
///
/// BiologicalSweepMemoryFileStore owns byte persistence.
///
/// A sweep is not exposed as successfully started unless durable persistence
/// also succeeds.
///
/// Persistence failure restores the previously durable semantic state and
/// surfaces the failure to the caller.
/// </summary>
public sealed class DurableBiologicalSweepMemory
{
    private readonly BiologicalSweepMemoryFileStore _store;

    private BiologicalSweepMemory _memory;


    public DurableBiologicalSweepMemory(
        BiologicalSweepMemoryFileStore store)
    {
        ArgumentNullException.ThrowIfNull(
            store);


        _store =
            store;

        _memory =
            _store.Load();
    }


    public BiologicalSweep? ActiveSweep =>
        _memory.ActiveSweep;


    /// <summary>
    /// Attempts to durably start one biological sweep.
    ///
    /// False means a sweep was already active.
    ///
    /// Repeating the start request does not rewrite durable state or reset the
    /// original StartedAtUtc value.
    ///
    /// Persistence failure restores the previously durable semantic state.
    /// </summary>
    public bool TryStart(
        DateTimeOffset startedAtUtc)
    {
        BiologicalSweep? previous =
            _memory.ActiveSweep;


        bool started =
            _memory.TryStart(
                startedAtUtc);


        if (!started)
        {
            return false;
        }


        try
        {
            _store.Save(
                _memory);

            return true;
        }
        catch
        {
            _memory =
                BiologicalSweepMemory.Restore(
                    previous);

            throw;
        }
    }
}
