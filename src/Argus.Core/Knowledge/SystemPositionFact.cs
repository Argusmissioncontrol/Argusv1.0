namespace Argus.Core;

/// <summary>
/// Authoritative accepted Frontier World Knowledge for one star system's
/// galactic position.
///
/// SystemAddress is the stable correlation key.
/// StarPos coordinates are expressed in light-years.
///
/// This is system-level World Knowledge, not CommanderState, Sweep Memory,
/// body-surface position, route information or navigation authority.
/// </summary>
public sealed record SystemPositionFact(
    long SystemAddress,
    string SystemName,
    double X,
    double Y,
    double Z,
    DateTimeOffset? ObservedAtUtc,
    DateTimeOffset? ChangedAtUtc);