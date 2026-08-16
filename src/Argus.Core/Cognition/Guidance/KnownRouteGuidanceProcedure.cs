using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Information;


namespace Argus.Core.Cognition.Guidance;


/// <summary>
/// Outcome of presenting one authoritative system arrival to an active
/// known-route guidance procedure.
///
/// These are procedure-state meanings only.
///
/// They are not Commander-facing wording or Judgement.
/// </summary>
public enum KnownRouteGuidanceAdvanceKind
{
    IgnoredInactive,

    Duplicate,

    Advanced,

    Completed,

    Deviated
}


/// <summary>
/// Semantic result of processing one authoritative arrival.
///
/// ExpectedSystemAddress is the waypoint ARGUS expected immediately before
/// processing the evidence.
///
/// ObservedSystemAddress is the authoritative arrived system.
///
/// A deviation deliberately preserves this distinction instead of rewriting
/// the established route.
/// </summary>
public sealed record KnownRouteGuidanceAdvanceResult(
    KnownRouteGuidanceAdvanceKind Kind,
    long? ExpectedSystemAddress,
    long ObservedSystemAddress,
    KnownRouteGuidanceArrival Arrival);


/// <summary>
/// BSR-07C / BSR-07D.
///
/// Process-local state for one explicitly delegated known-route guidance
/// procedure.
///
/// The procedure begins only from an already-established
/// KnownRouteGuidanceRouteResolution.
///
/// It owns procedural progress through that established sequence.
///
/// BSR-07D allows that progress to change only from authoritative system-arrival
/// facts resolved from fresh FSDJump observations.
///
/// It does not own:
///
/// - historical traversal truth;
/// - ship capability truth;
/// - route establishment;
/// - Commander State;
/// - durable Memory;
/// - Judgement;
/// - Commander-facing language;
/// - clipboard presentation;
/// - NavRoute;
/// - Galaxy Map control;
/// - ship-control authority.
///
/// Persistence across ARGUS restart is deliberately not earned yet.
/// </summary>
public sealed class KnownRouteGuidanceProcedure
{
    private IReadOnlyList<HistoricalBacktrackLeg> _legs =
        Array.Empty<HistoricalBacktrackLeg>();


    private KnownRouteGuidanceArrival? _lastAcceptedArrival;


    /// <summary>
    /// True only while at least one established travel leg remains to be
    /// completed.
    /// </summary>
    public bool IsActive { get; private set; }


    /// <summary>
    /// The resolved semantic target supplied by BSR-07A / BSR-07B.
    ///
    /// A zero-leg already-there resolution may preserve this target while
    /// remaining inactive.
    /// </summary>
    public KnownRouteGuidanceTarget? Target { get; private set; }


    /// <summary>
    /// Snapshot of the established BSR-06 semantic backtrack legs.
    ///
    /// Original HistoricalTraversalFact evidence remains attached to every
    /// leg unchanged.
    /// </summary>
    public IReadOnlyList<HistoricalBacktrackLeg> Legs =>
        _legs;


    /// <summary>
    /// Index of the next unresolved leg.
    /// </summary>
    public int NextLegIndex { get; private set; }


    /// <summary>
    /// Stable SystemAddress of the next waypoint, when active.
    /// </summary>
    public long? NextWaypointSystemAddress
    {
        get
        {
            if (
                !IsActive ||
                NextLegIndex < 0 ||
                NextLegIndex >= _legs.Count
            )
            {
                return null;
            }


            return _legs[NextLegIndex]
                .ToSystemAddress;
        }
    }


    /// <summary>
    /// Stable final target system identity retained for the delegated
    /// procedure.
    /// </summary>
    public long? FinalTargetSystemAddress =>
        Target?.SystemAddress;


    /// <summary>
    /// Starts process-local guidance from a route already established by
    /// KnownRouteGuidanceRouteResolver.
    ///
    /// Returns true only when there is at least one travel leg to perform.
    ///
    /// A valid zero-leg route means the Commander is already at the target.
    /// The target is preserved, but no active travel procedure is created.
    ///
    /// Failed or internally incomplete route resolutions fail closed.
    /// </summary>
    public bool TryStart(
        KnownRouteGuidanceRouteResolution? route)
    {
        if (
            route is null ||
            !route.IsEstablished ||
            route.Target is null ||
            route.HistoricalBacktrack is null ||
            !route.HistoricalBacktrack.IsKnownRoute
        )
        {
            Clear();

            return false;
        }


        Target =
            route.Target;

        NextLegIndex =
            0;

        _lastAcceptedArrival =
            null;


        HistoricalBacktrackLeg[] legs =
            route.HistoricalBacktrack
                .Legs
                .ToArray();


        _legs =
            Array.AsReadOnly(
                legs);


        if (_legs.Count == 0)
        {
            IsActive =
                false;

            return false;
        }


        IsActive =
            true;

        return true;
    }


    /// <summary>
    /// Applies one authoritative arrived-system fact to the current delegated
    /// guidance procedure.
    ///
    /// Progress rules:
    ///
    /// - exact replay of the last accepted arrival is Duplicate;
    /// - inactive procedure ignores unrelated new arrival evidence;
    /// - direct authoritative arrival at the final target completes;
    /// - arrival at the expected next waypoint advances exactly one leg;
    /// - arrival anywhere else is a deviation and fails the procedure closed.
    ///
    /// A deviation does not rewrite or search for a replacement route.
    ///
    /// Route re-resolution, if later earned, must be explicit.
    /// </summary>
    public KnownRouteGuidanceAdvanceResult Advance(
        KnownRouteGuidanceArrival arrival)
    {
        ArgumentNullException.ThrowIfNull(
            arrival);


        long? expectedSystemAddress =
            NextWaypointSystemAddress;


        // Fresh-journal plumbing may later replay the same already-accepted
        // Frontier observation.
        //
        // Exact evidence replay is idempotent rather than becoming either
        // another advancement or a false deviation.

        if (
            _lastAcceptedArrival is not null &&
            IsSameArrivalEvidence(
                _lastAcceptedArrival,
                arrival)
        )
        {
            return Result(
                KnownRouteGuidanceAdvanceKind.Duplicate,
                expectedSystemAddress,
                arrival);
        }


        if (!IsActive)
        {
            return Result(
                KnownRouteGuidanceAdvanceKind.IgnoredInactive,
                expectedSystemAddress,
                arrival);
        }


        // The Commander may legitimately arrive directly at the final target
        // without traversing every previously established intermediate
        // waypoint.
        //
        // The FSDJump proves final arrival. It does NOT prove the skipped
        // intermediate systems were visited.

        if (
            FinalTargetSystemAddress.HasValue &&
            arrival.SystemAddress ==
                FinalTargetSystemAddress.Value
        )
        {
            _lastAcceptedArrival =
                arrival;

            NextLegIndex =
                _legs.Count;

            IsActive =
                false;


            return Result(
                KnownRouteGuidanceAdvanceKind.Completed,
                expectedSystemAddress,
                arrival);
        }


        if (
            expectedSystemAddress.HasValue &&
            arrival.SystemAddress ==
                expectedSystemAddress.Value
        )
        {
            _lastAcceptedArrival =
                arrival;

            NextLegIndex++;


            if (NextLegIndex >= _legs.Count)
            {
                IsActive =
                    false;


                return Result(
                    KnownRouteGuidanceAdvanceKind.Completed,
                    expectedSystemAddress,
                    arrival);
            }


            return Result(
                KnownRouteGuidanceAdvanceKind.Advanced,
                expectedSystemAddress,
                arrival);
        }


        // Authoritative arrival somewhere other than the expected waypoint or
        // final target means the established procedure no longer describes the
        // Commander's actual travel.
        //
        // Fail closed. Do not silently repair, reroute, or search.

        IsActive =
            false;


        return Result(
            KnownRouteGuidanceAdvanceKind.Deviated,
            expectedSystemAddress,
            arrival);
    }


    private static bool IsSameArrivalEvidence(
        KnownRouteGuidanceArrival accepted,
        KnownRouteGuidanceArrival candidate)
    {
        return
            accepted.SystemAddress ==
                candidate.SystemAddress &&
            accepted.ObservedAtUtc ==
                candidate.ObservedAtUtc &&
            accepted.Evidence ==
                candidate.Evidence;
    }


    private static KnownRouteGuidanceAdvanceResult Result(
        KnownRouteGuidanceAdvanceKind kind,
        long? expectedSystemAddress,
        KnownRouteGuidanceArrival arrival)
    {
        return new KnownRouteGuidanceAdvanceResult(
            Kind:
                kind,
            ExpectedSystemAddress:
                expectedSystemAddress,
            ObservedSystemAddress:
                arrival.SystemAddress,
            Arrival:
                arrival);
    }


    private void Clear()
    {
        IsActive =
            false;

        Target =
            null;

        NextLegIndex =
            0;

        _lastAcceptedArrival =
            null;

        _legs =
            Array.Empty<HistoricalBacktrackLeg>();
    }
}