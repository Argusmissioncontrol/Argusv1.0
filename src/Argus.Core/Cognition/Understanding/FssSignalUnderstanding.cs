namespace Argus.Core.Cognition.Understanding;

// -----------------------------------------------------------------------------
// FM-036.
//
// Broad deterministic Understanding for fresh Frontier FSSSignalDiscovered
// evidence.
//
// This layer answers:
//
//     What sort of system-level signal did ARGUS observe?
//
// It does NOT answer:
//
//     Is it important?
//     Should we visit it?
//     Is it dangerous to the Commander right now?
//     Should ARGUS speak?
//
// Those remain downstream Context / Judgement questions.
//
// Raw Frontier identity is preserved alongside bounded ARGUS classification.
// Unknown values remain Unknown rather than being guessed.
// -----------------------------------------------------------------------------

public enum FssSignalDomain
{
    Unknown,

    Infrastructure,

    ActivitySite,

    TransientUss,

    Phenomenon
}


public enum FssSignalKind
{
    Unknown,

    FleetCarrier,

    Station,

    Outpost,

    Installation,

    Megaship,

    NavBeacon,

    ResourceExtractionSite,

    ConflictZone,

    DistressCall,

    DegradedEmissions,

    EncodedEmissions,

    HighGradeEmissions,

    WeaponsFire,

    ConvoyDispersal,

    CeremonialComms,

    PowerWreckage,

    PowerConvoy,

    PowerWeaponsFire,

    PowerConvoyDistress,

    NonHumanSignal,

    NotableStellarPhenomenon
}


/// <summary>
/// Semantic interpretation of one fresh Frontier FSSSignalDiscovered event.
///
/// The record deliberately preserves raw Frontier identity so future game
/// changes do not silently become whatever ARGUS happens to call them.
///
/// ThreatLevel is preserved as Frontier evidence only.
///
/// ARGUS does not currently interpret the numeric value into a danger band.
///
/// TimeRemaining is likewise preserved as the raw Frontier numeric value.
/// This contract does not assign a unit or expiry policy that the current
/// evidence has not separately established.
///
/// This occurrence Understanding is not durable World Knowledge yet.
/// It does not establish Commander intent, strategic value, visit priority,
/// material contents, payout, rarity, or communication policy.
/// </summary>
public sealed record FssSignalUnderstanding(
    long? SystemAddress,
    FssSignalDomain Domain,
    FssSignalKind Kind,
    string? SignalType,
    string? SignalName,
    string? SignalNameLocalised,
    string? UssType,
    string? UssTypeLocalised,
    int? ThreatLevel,
    double? TimeRemaining,
    string? SpawningFaction,
    string? SpawningFactionLocalised,
    string? SpawningState,
    string? SpawningStateLocalised,
    string? SpawningPower,
    string? OpposingPower,
    bool? IsStation,
    DateTimeOffset ObservedAtUtc);