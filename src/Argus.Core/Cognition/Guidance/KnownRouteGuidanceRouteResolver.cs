using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Information;


namespace Argus.Core.Cognition.Guidance;


/// <summary>
/// BSR-07B.
///
/// Result of asking whether ARGUS can truthfully establish a known historical
/// route to an already-resolved guidance target.
///
/// IsEstablished means the underlying BSR-06 historical backtrack reached the
/// requested target.
///
/// This is still semantic route establishment only.
///
/// It is not:
///
/// - an active waypoint procedure;
/// - navigation authority;
/// - Commander-facing language;
/// - clipboard presentation;
/// - Galaxy Map automation;
/// - a NavRoute result.
/// </summary>
public sealed record KnownRouteGuidanceRouteResolution(
    bool IsEstablished,
    KnownRouteGuidanceTarget? Target,
    HistoricalBacktrackResolution? HistoricalBacktrack);


/// <summary>
/// BSR-07B.
///
/// Composes an already-resolved guidance target with authoritative current State,
/// historical traversal Knowledge, and current reported ordinary ship capability.
///
/// HistoricalBacktrackResolver remains the owner of historical backtracking
/// truth.
///
/// This layer deliberately does not improve, repair, reroute, or reinterpret a
/// failed BSR-06 resolution.
///
/// In particular it does not:
///
/// - search alternate historical paths;
/// - stitch unrelated historical edges together;
/// - use SystemPositionKnowledge to invent routing;
/// - use NavRoute;
/// - use an external route provider;
/// - infer current fuel sufficiency;
/// - grant current neutron capability from historical BoostUsed;
/// - create active waypoint state;
/// - perform clipboard presentation;
/// - grant navigation authority.
/// </summary>
public sealed class KnownRouteGuidanceRouteResolver
{
    private readonly HistoricalBacktrackResolver
        _historicalBacktrackResolver =
            new();


    public KnownRouteGuidanceRouteResolution Resolve(
        KnownRouteGuidanceTarget? target,
        CommanderState? state,
        IEnumerable<HistoricalTraversalFact>? traversals,
        ShipJumpCapabilityFact? currentCapability)
    {
        if (target is null)
        {
            return new KnownRouteGuidanceRouteResolution(
                IsEstablished:
                    false,
                Target:
                    null,
                HistoricalBacktrack:
                    null);
        }


        HistoricalBacktrackResolution historicalBacktrack =
            _historicalBacktrackResolver.Resolve(
                currentSystemAddress:
                    state?.CurrentSystemAddress,
                targetSystemAddress:
                    target.SystemAddress,
                traversals:
                    traversals,
                currentCapability:
                    currentCapability);


        return new KnownRouteGuidanceRouteResolution(
            IsEstablished:
                historicalBacktrack.IsKnownRoute,
            Target:
                target,
            HistoricalBacktrack:
                historicalBacktrack);
    }
}