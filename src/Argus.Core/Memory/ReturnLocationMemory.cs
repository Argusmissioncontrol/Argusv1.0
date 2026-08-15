namespace Argus.Core.Memory;

/// <summary>
/// Semantic transition produced while evaluating the current authoritative
/// Commander location against unresolved return-location Memory.
/// </summary>
public enum ReturnLocationMemoryTransition
{
    None,

    ArmedForReturn,

    Resolved
}


/// <summary>
/// FM-047 / FM-048.
///
/// Owns one bounded return-location open loop.
///
/// Memory creation requires an explicit caller decision plus authoritative
/// current SystemAddress.
///
/// This class does not interpret Commander language.
///
/// This class does not perform Judgement, communication, navigation or action.
///
/// Unknown location evidence never becomes departure or return.
/// </summary>
public sealed class ReturnLocationMemory
{
    public ReturnLocationOpenLoop? Current { get; private set; }


    public bool HasUnresolvedOpenLoop =>
        Current is not null &&
        !Current.IsResolved;


    /// <summary>
    /// Attempts to create a new unresolved return-location open loop.
    ///
    /// False means the Memory was not created.
    ///
    /// Reasons currently include:
    /// - current authoritative system identity is Unknown;
    /// - another unresolved return-location open loop already exists.
    ///
    /// Existing unresolved Memory is never silently replaced.
    /// </summary>
    public bool TryRemember(
        CommanderState state,
        DateTimeOffset createdAtUtc)
    {
        ArgumentNullException.ThrowIfNull(
            state);


        if (!state.CurrentSystemAddress.HasValue)
        {
            return false;
        }


        if (HasUnresolvedOpenLoop)
        {
            return false;
        }


        Current =
            new ReturnLocationOpenLoop(
                SystemAddress:
                    state.CurrentSystemAddress.Value,
                BodyId:
                    state.CurrentBodyId,
                SystemName:
                    NormalizeLabel(
                        state.CurrentSystem),
                CreatedAtUtc:
                    createdAtUtc.ToUniversalTime(),
                ArmedAtUtc:
                    null,
                ResolvedAtUtc:
                    null);


        return true;
    }


    /// <summary>
    /// Observes authoritative current location State.
    ///
    /// A newly remembered location cannot resolve immediately because the
    /// Commander was already there when it was remembered.
    ///
    /// The open loop first becomes armed only after authoritative State proves
    /// the Commander away from the target.
    ///
    /// Once armed, a later authoritative identity match resolves it.
    /// </summary>
    public ReturnLocationMemoryTransition Observe(
        CommanderState state,
        DateTimeOffset observedAtUtc)
    {
        ArgumentNullException.ThrowIfNull(
            state);


        ReturnLocationOpenLoop? current =
            Current;


        if (
            current is null ||
            current.IsResolved
        )
        {
            return
                ReturnLocationMemoryTransition.None;
        }


        DateTimeOffset timestamp =
            observedAtUtc.ToUniversalTime();


        if (!current.IsArmed)
        {
            // Departure must be proven after the explicit Memory request.
            // Historical or stale evidence cannot arm future unfinished
            // business.
            if (timestamp <= current.CreatedAtUtc)
            {
                return
                    ReturnLocationMemoryTransition.None;
            }


            if (!IsDefinitelyAway(
                    current,
                    state))
            {
                return
                    ReturnLocationMemoryTransition.None;
            }


            Current =
                current with
                {
                    ArmedAtUtc =
                        timestamp
                };


            return
                ReturnLocationMemoryTransition
                    .ArmedForReturn;
        }


        // Return must be proven after the departure that armed the loop.
        // Replayed or stale evidence cannot resolve unfinished business.
        if (
            current.ArmedAtUtc.HasValue &&
            timestamp <= current.ArmedAtUtc.Value
        )
        {
            return
                ReturnLocationMemoryTransition.None;
        }


        if (!IsReturnMatch(
                current,
                state))
        {
            return
                ReturnLocationMemoryTransition.None;
        }


        Current =
            current with
            {
                ResolvedAtUtc =
                    timestamp
            };


        return
            ReturnLocationMemoryTransition.Resolved;
    }


    internal static ReturnLocationMemory Restore(
        ReturnLocationOpenLoop? current)
    {
        return new ReturnLocationMemory
        {
            Current =
                current
        };
    }


    private static bool IsDefinitelyAway(
        ReturnLocationOpenLoop target,
        CommanderState state)
    {
        if (!state.CurrentSystemAddress.HasValue)
        {
            return false;
        }


        if (
            state.CurrentSystemAddress.Value !=
            target.SystemAddress
        )
        {
            return true;
        }


        if (!target.BodyId.HasValue)
        {
            return false;
        }


        if (!state.CurrentBodyId.HasValue)
        {
            return false;
        }


        return
            state.CurrentBodyId.Value !=
            target.BodyId.Value;
    }


    private static bool IsReturnMatch(
        ReturnLocationOpenLoop target,
        CommanderState state)
    {
        if (
            !state.CurrentSystemAddress.HasValue ||
            state.CurrentSystemAddress.Value !=
                target.SystemAddress
        )
        {
            return false;
        }


        if (!target.BodyId.HasValue)
        {
            return true;
        }


        return
            state.CurrentBodyId.HasValue &&
            state.CurrentBodyId.Value ==
                target.BodyId.Value;
    }


    private static string? NormalizeLabel(
        string? label)
    {
        // CommanderState currently carries "Unknown" as a legacy
        // unknown-label sentinel.
        //
        // Memory must not depend on CommanderBriefing merely to interpret
        // descriptive metadata.
        if (
            string.IsNullOrWhiteSpace(
                label) ||
            string.Equals(
                label,
                "Unknown",
                StringComparison.Ordinal)
        )
        {
            return null;
        }


        return
            label.Trim();
    }
}
