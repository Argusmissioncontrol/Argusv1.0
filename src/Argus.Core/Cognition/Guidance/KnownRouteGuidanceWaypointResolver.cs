namespace Argus.Core.Cognition.Guidance;


/// <summary>
/// BSR-07E1.
///
/// Semantic next-waypoint result for an active known-route guidance procedure.
///
/// SystemAddress is the stable authoritative system identity.
///
/// SystemName is resolved from SystemPositionKnowledge so Presentation does not
/// invent or own waypoint identity.
///
/// This result is not:
///
/// - clipboard state;
/// - Commander-facing language;
/// - a route-planning result;
/// - NavRoute;
/// - navigation authority.
/// </summary>
public sealed record KnownRouteGuidanceWaypoint(
    long SystemAddress,
    string SystemName,
    int LegIndex,
    int LegCount,
    bool IsFinalTarget);


/// <summary>
/// BSR-07E1.
///
/// Resolves the next semantic waypoint of an already-active guidance procedure.
///
/// The procedure owns which established leg is next.
///
/// SystemPositionKnowledge owns the known system name associated with the stable
/// SystemAddress.
///
/// This resolver is read-only.
///
/// It does not:
///
/// - advance the procedure;
/// - alter World Knowledge;
/// - establish or recalculate a route;
/// - search alternate routes;
/// - use NavRoute;
/// - access the Windows clipboard;
/// - perform Commander-facing Expression;
/// - grant navigation authority.
/// </summary>
public sealed class KnownRouteGuidanceWaypointResolver
{
    public KnownRouteGuidanceWaypoint? Resolve(
        KnownRouteGuidanceProcedure? procedure,
        SystemPositionKnowledge? positions)
    {
        if (
            procedure is null ||
            positions is null ||
            !procedure.IsActive ||
            !procedure.NextWaypointSystemAddress.HasValue
        )
        {
            return null;
        }


        long systemAddress =
            procedure.NextWaypointSystemAddress.Value;


        SystemPositionFact? position =
            positions.Find(
                systemAddress);


        if (
            position is null ||
            string.IsNullOrWhiteSpace(
                position.SystemName) ||
            position.SystemName ==
                CommanderBriefing.Unknown
        )
        {
            return null;
        }


        return new KnownRouteGuidanceWaypoint(
            SystemAddress:
                systemAddress,
            SystemName:
                position.SystemName,
            LegIndex:
                procedure.NextLegIndex,
            LegCount:
                procedure.Legs.Count,
            IsFinalTarget:
                procedure.FinalTargetSystemAddress.HasValue &&
                systemAddress ==
                    procedure.FinalTargetSystemAddress.Value);
    }
}