namespace Argus.Core;


/// <summary>
/// Authoritative Frontier-reported ordinary jump capability from the latest
/// accepted Loadout evidence.
///
/// This is factual Knowledge.
///
/// ReportedMaxJumpRangeLy is the MaxJumpRange value Frontier supplied in the
/// Loadout event.
///
/// It is deliberately not:
///
/// - guaranteed presently executable jump distance;
/// - neutron / jet-cone boosted capability;
/// - synthesis-injected capability;
/// - historically achieved jump distance;
/// - route feasibility;
/// - fewest-jump routing;
/// - navigation authority.
///
/// ShipId is retained as Frontier identity metadata for this observation.
///
/// ARGUS does not assume the numeric ShipID is a globally unique historical
/// identity across all ships forever.
/// </summary>
public sealed record ShipJumpCapabilityFact(
    long ShipId,
    string ShipType,
    double ReportedMaxJumpRangeLy,
    DateTimeOffset ObservedAtUtc,
    DateTimeOffset ChangedAtUtc);