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
    long Flags = 0,
    double? Latitude = null,
    double? Longitude = null,
    double? PlanetRadius = null,
    string? BodyName = null,
    EliteStatusDestination? Destination = null)
{
    private const long LowFuelFlag =
        1L << 19;

    private const long OverHeatingFlag =
        1L << 20;

    private const long HasLatitudeLongitudeFlag =
        1L << 21;

    private const long BeingInterdictedFlag =
        1L << 23;

    /// <summary>
    /// True when Elite reports that latitude/longitude are currently valid.
    ///
    /// This is Frontier Status.json Flags bit 21.
    /// </summary>
    public bool HasLatitudeLongitude =>
        (Flags & HasLatitudeLongitudeFlag) != 0;


    /// <summary>
    /// True when the current Status.json snapshot contains enough factual
    /// planetary position information for ARGUS to perform a deterministic
    /// surface-distance calculation.
    ///
    /// This does not infer activity, destination, sampling intent, or
    /// biological significance.
    /// </summary>
    public bool HasUsableSurfacePosition =>
        HasLatitudeLongitude &&
        Latitude is >= -90.0 and <= 90.0 &&
        Longitude is >= -180.0 and <= 180.0 &&
        PlanetRadius > 0.0 &&
        !string.IsNullOrWhiteSpace(
            BodyName);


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


    /// <summary>
    /// True when Elite reports that the Commander is currently
    /// being interdicted.
    ///
    /// This is Frontier Status.json Flags bit 23.
    ///
    /// This is a decoded telemetry fact only. It does not decide
    /// danger, attention, Judgement, communication, or behaviour.
    /// </summary>
    public bool BeingInterdictedActive =>
        (Flags & BeingInterdictedFlag) != 0;
}
