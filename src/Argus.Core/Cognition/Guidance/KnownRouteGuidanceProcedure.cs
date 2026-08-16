using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Information;


namespace Argus.Core.Cognition.Guidance;


/// <summary>
/// BSR-07C.
///
/// Process-local state for one explicitly delegated known-route guidance
/// procedure.
///
/// This procedure begins only from an already-established
/// KnownRouteGuidanceRouteResolution.
///
/// It owns procedural progress through that established sequence.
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
/// Persistence across ARGUS restart is deliberately not earned by BSR-07C.
/// </summary>
public sealed class KnownRouteGuidanceProcedure
{
    private IReadOnlyList<HistoricalBacktrackLeg> _legs =
        Array.Empty<HistoricalBacktrackLeg>();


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
    ///
    /// BSR-07C creates the procedure only.
    /// Authoritative FSDJump-driven advancement is earned separately by
    /// BSR-07D.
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


    private void Clear()
    {
        IsActive =
            false;

        Target =
            null;

        NextLegIndex =
            0;

        _legs =
            Array.Empty<HistoricalBacktrackLeg>();
    }
}
