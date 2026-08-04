namespace Argus.Core.Cognition.Perception;

/// <summary>
/// Authoritative live status facts reported by Elite Dangerous
/// through Status.json.
///
/// This type contains factual telemetry only.
/// It must not infer Commander intent, activity, context,
/// judgement, or behaviour.
///
/// Named properties may decode documented Status flags into
/// factual conditions while preserving the original raw Flags value.
///
/// Operation SCAVENGER:
/// Additional status facts should be exposed only when an ARGUS
/// capability demonstrates a concrete need for them.
/// </summary>
public sealed record EliteStatus(
    DateTimeOffset Timestamp,
    string? SelectedWeapon,
    string? SelectedWeaponLocalised,
    long Flags = 0)
{
    private const long LowFuelFlag =
        1L << 19;

    private const long OverHeatingFlag =
        1L << 20;

    /// <summary>
    /// True when Elite's authoritative low-fuel warning flag
    /// is currently active.
    ///
    /// This is a decoded telemetry fact, not a judgement.
    /// </summary>
    public bool LowFuelWarningActive =>
        (Flags & LowFuelFlag) != 0;

    /// <summary>
    /// True when Elite reports that the ship is currently
    /// overheating above its warning threshold.
    ///
    /// This is a decoded telemetry fact, not a judgement
    /// about how dangerous the condition is.
    /// </summary>
    public bool OverHeatingActive =>
        (Flags & OverHeatingFlag) != 0;
}