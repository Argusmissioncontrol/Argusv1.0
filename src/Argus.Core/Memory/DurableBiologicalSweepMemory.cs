using Argus.Core;

namespace Argus.Core.Memory;

/// <summary>
/// Coordinates semantic Biological Sweep Memory with durable storage.
///
/// BiologicalSweepMemory owns semantic state.
///
/// IBiologicalSweepMemoryStore supplies byte persistence.
///
/// A semantic mutation is not exposed as successful durable Memory unless its
/// resulting state was also persisted successfully.
///
/// Persistence failure restores the previously durable semantic state and
/// surfaces the failure to the caller.
/// </summary>
public sealed class DurableBiologicalSweepMemory
{
    private readonly IBiologicalSweepMemoryStore _store;

    private BiologicalSweepMemory _memory;


    public DurableBiologicalSweepMemory(
        IBiologicalSweepMemoryStore store)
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


    public IReadOnlyList<BodyBiologyKey> CandidateBodyKeys =>
        _memory.CandidateBodyKeys;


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
        BiologicalSweep? previousSweep =
            _memory.ActiveSweep;

        BodyBiologyKey[] previousCandidates =
            _memory
                .CandidateBodyKeys
                .ToArray();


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
                    previousSweep,
                    previousCandidates);

            throw;
        }
    }


    /// <summary>
    /// Attempts to durably retain one candidate body identity in the active
    /// Biological Sweep.
    ///
    /// False means semantic Memory did not change:
    ///
    /// - no sweep was active; or
    /// - the exact stable body identity was already retained.
    ///
    /// Duplicate candidate requests therefore do not rewrite durable storage.
    ///
    /// Persistence failure restores the previously durable semantic state.
    /// </summary>
    public bool TryAddCandidate(
        BodyBiologyKey bodyKey)
    {
        BiologicalSweep? previousSweep =
            _memory.ActiveSweep;

        BodyBiologyKey[] previousCandidates =
            _memory
                .CandidateBodyKeys
                .ToArray();


        bool added =
            _memory.TryAddCandidate(
                bodyKey);


        if (!added)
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
                    previousSweep,
                    previousCandidates);

            throw;
        }
    }
}