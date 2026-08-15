namespace Argus.Core.Memory;

/// <summary>
/// FM-047 / FM-048.
///
/// One Commander-created piece of unfinished return-location business.
///
/// Stable Frontier identity owns matching.
///
/// Labels are descriptive metadata only.
///
/// CreatedAtUtc records when ARGUS accepted the explicit Memory request.
/// ArmedAtUtc records when authoritative State later proved the Commander away.
/// ResolvedAtUtc records when authoritative State later proved the return.
///
/// This is Memory.
///
/// It is not current Commander State, a navigation target, a continuing
/// Commander objective, or authority to act.
/// </summary>
public sealed record ReturnLocationOpenLoop(
    long SystemAddress,
    int? BodyId,
    string? SystemName,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? ArmedAtUtc,
    DateTimeOffset? ResolvedAtUtc)
{
    public bool IsBodyScoped =>
        BodyId.HasValue;

    public bool IsArmed =>
        ArmedAtUtc.HasValue;

    public bool IsResolved =>
        ResolvedAtUtc.HasValue;
}
