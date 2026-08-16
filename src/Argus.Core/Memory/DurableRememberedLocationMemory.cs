namespace Argus.Core.Memory;

/// <summary>
/// FM-049.
///
/// Coordinates semantic remembered-location Memory with durable storage.
///
/// RememberedLocationMemory remains the semantic owner.
///
/// RememberedLocationMemoryFileStore remains byte persistence only.
///
/// A semantic mutation is not exposed as successful durable Memory unless the
/// resulting collection was also persisted successfully.
///
/// Persistence failure restores the previously durable semantic collection and
/// surfaces the failure to the caller.
/// </summary>
public sealed class DurableRememberedLocationMemory
{
    private readonly RememberedLocationMemoryFileStore _store;

    private RememberedLocationMemory _memory;


    public DurableRememberedLocationMemory(
        RememberedLocationMemoryFileStore store)
    {
        ArgumentNullException.ThrowIfNull(
            store);


        _store =
            store;

        _memory =
            _store.Load();
    }


    public IReadOnlyList<RememberedLocation> Locations =>
        _memory.Locations;


    /// <summary>
    /// Attempts to durably remember one system.
    ///
    /// False means that the stable system identity was already remembered.
    ///
    /// Persistence failure is surfaced and semantic state is rolled back to
    /// the previously durable collection.
    /// </summary>
    public bool TryRememberSystem(
        long systemAddress,
        string? systemName,
        DateTimeOffset rememberedAtUtc)
    {
        RememberedLocation[] previous =
            _memory
                .Locations
                .ToArray();


        bool remembered =
            _memory.TryRememberSystem(
                systemAddress,
                systemName,
                rememberedAtUtc);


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
                RememberedLocationMemory.Restore(
                    previous);

            throw;
        }
    }


    /// <summary>
    /// Attempts to durably remember one selected body.
    ///
    /// False means that the exact stable SystemAddress + BodyId identity was
    /// already remembered.
    ///
    /// Persistence failure is surfaced and semantic state is rolled back to
    /// the previously durable collection.
    /// </summary>
    public bool TryRememberBody(
        long systemAddress,
        int bodyId,
        string? bodyName,
        DateTimeOffset rememberedAtUtc)
    {
        RememberedLocation[] previous =
            _memory
                .Locations
                .ToArray();


        bool remembered =
            _memory.TryRememberBody(
                systemAddress,
                bodyId,
                bodyName,
                rememberedAtUtc);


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
                RememberedLocationMemory.Restore(
                    previous);

            throw;
        }
    }


    /// <summary>
    /// Attempts to durably forget exactly the most recently successfully
    /// created remembered-location pin.
    ///
    /// False means there are no pins to remove.
    ///
    /// Persistence failure is surfaced and the full previous semantic
    /// collection is restored.
    /// </summary>
    public bool TryForgetLast(
        out RememberedLocation? forgotten)
    {
        RememberedLocation[] previous =
            _memory
                .Locations
                .ToArray();


        bool removed =
            _memory.TryForgetLast(
                out forgotten);


        if (!removed)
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
                RememberedLocationMemory.Restore(
                    previous);

            forgotten =
                null;

            throw;
        }
    }
}
