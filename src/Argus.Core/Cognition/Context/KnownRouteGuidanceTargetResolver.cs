using Argus.Core.Cognition.Concepts;
using Argus.Core.Memory;


namespace Argus.Core.Cognition.Context;


/// <summary>
/// BSR-07A.
///
/// Factual target resolved from the referent of an explicit known-route
/// guidance request.
///
/// Stable Frontier SystemAddress owns system identity.
///
/// BodyId and SystemName are preserved metadata from the original
/// return-location Memory.
///
/// ReturnLocationEvidence preserves the Memory fact that supplied the referent.
///
/// This record is not a route, waypoint procedure, recommendation or navigation
/// authority.
/// </summary>
public sealed record KnownRouteGuidanceTarget(
    long SystemAddress,
    int? BodyId,
    string? SystemName,
    ReturnLocationOpenLoop ReturnLocationEvidence);


/// <summary>
/// BSR-07A.
///
/// Resolves the deliberately narrow meaning of "there" for the first accepted
/// known-route guidance scenario.
///
/// For:
///
///     Take me back there.
///
/// "there" means the current unresolved ReturnLocation Memory.
///
/// This resolver does not:
///
/// - interpret arbitrary place language;
/// - search RememberedLocation Memory;
/// - establish a route;
/// - inspect historical traversals;
/// - inspect ship capability;
/// - create or advance waypoint state;
/// - perform Judgement;
/// - communicate;
/// - access the Windows clipboard;
/// - use NavRoute;
/// - grant navigation authority.
/// </summary>
public sealed class KnownRouteGuidanceTargetResolver
{
    public KnownRouteGuidanceTarget? Resolve(
        CommanderGuidanceReferent referent,
        ReturnLocationOpenLoop? returnLocation)
    {
        if (
            referent !=
                CommanderGuidanceReferent.ReturnLocation ||
            returnLocation is null ||
            returnLocation.IsResolved
        )
        {
            return null;
        }


        return new KnownRouteGuidanceTarget(
            SystemAddress:
                returnLocation.SystemAddress,
            BodyId:
                returnLocation.BodyId,
            SystemName:
                returnLocation.SystemName,
            ReturnLocationEvidence:
                returnLocation);
    }
}