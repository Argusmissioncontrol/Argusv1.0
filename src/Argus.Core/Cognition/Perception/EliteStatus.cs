namespace Argus.Core.Cognition.Perception;

/// <summary>
/// Authoritative live status facts reported by Elite Dangerous
/// through Status.json.
///
/// This type contains observations only.
/// It must not infer Commander intent, activity, or behaviour.
///
/// Operation SCAVENGER:
/// Initial seam for Status.json perception.
/// Additional status facts should be added only when an ARGUS
/// capability demonstrates a concrete need for them.
/// </summary>
public sealed record EliteStatus(
    DateTimeOffset Timestamp,
    string? SelectedWeapon,
    string? SelectedWeaponLocalised,
    long Flags = 0);