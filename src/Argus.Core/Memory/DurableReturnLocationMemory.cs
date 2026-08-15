namespace Argus.Core.Memory;

/// <summary>
/// FM-047 / FM-048.
///
/// Owns durability coordination for the bounded return-location Memory
/// capability.
///
/// ReturnLocationMemory remains the semantic owner of what is remembered,
/// whether authoritative State proves departure, and whether a later return
/// resolves the open loop.
///
/// ReturnLocationMemoryFileStore remains byte persistence only.
///
/// This class keeps those two responsibilities coherent across application
/// lifetime and restart.
///
/// A semantic mutation is not exposed as successful durable Memory unless its
/// resulting record was also persisted successfully.
/// </summary>
public sealed class DurableReturnLocationMemory
{
    private readonly ReturnLocationMemoryFileStore _store;

    private ReturnLocationMemory _memory;


    public DurableReturnLocationMemory(
        ReturnLocationMemoryFileStore store)
    {
        ArgumentNullException.ThrowIfNull(
            store);


        _store =
            store;

        _memory =
            _store.Load();
    }


    public ReturnLocationOpenLoop? Current =>
        _memory.Current;


    public bool HasUnresolvedOpenLoop =>
        _memory.HasUnresolvedOpenLoop;


    /// <summary>
    /// Attempts to create durable unfinished return-location business from an
    /// explicit Commander request and authoritative current State.
    ///
    /// False means the semantic Memory owner refused creation, for example
    /// because current system identity is Unknown or an unresolved open loop
    /// already exists.
    ///
    /// Persistence failure is not converted into false. It is surfaced to the
    /// caller and the in-memory semantic state is restored to its prior value.
    /// </summary>
    public bool TryRemember(
        CommanderState state,
        DateTimeOffset createdAtUtc)
    {
        ArgumentNullException.ThrowIfNull(
            state);


        ReturnLocationOpenLoop? previous =
            _memory.Current;


        bool remembered =
            _memory.TryRemember(
                state,
                createdAtUtc);


        if (!remembered)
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
                ReturnLocationMemory.Restore(
                    previous);

            throw;
        }
    }


    /// <summary>
    /// Observes authoritative current State for departure / return lifecycle
    /// changes.
    ///
    /// No semantic transition means no persistence write is required.
    ///
    /// If persistence fails after a semantic transition, the in-memory Memory
    /// is restored to the previously durable state and the failure is surfaced.
    /// </summary>
    public ReturnLocationMemoryTransition Observe(
        CommanderState state,
        DateTimeOffset observedAtUtc)
    {
        ArgumentNullException.ThrowIfNull(
            state);


        ReturnLocationOpenLoop? previous =
            _memory.Current;


        ReturnLocationMemoryTransition transition =
            _memory.Observe(
                state,
                observedAtUtc);


        if (transition ==
            ReturnLocationMemoryTransition.None)
        {
            return transition;
        }


        try
        {
            _store.Save(
                _memory);

            return transition;
        }
        catch
        {
            _memory =
                ReturnLocationMemory.Restore(
                    previous);

            throw;
        }
    }
}
