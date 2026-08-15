namespace Argus.Core.Memory;

/// <summary>
/// FM-049.
///
/// One Commander-requested remembered location.
///
/// Stable Frontier identity owns matching.
///
/// SystemAddress identifies the star system.
///
/// BodyId, when eventually supported, scopes the remembered location to one
/// body inside that system.
///
/// Label is descriptive metadata only.
///
/// RememberedAtUtc records when ARGUS accepted the explicit Memory request.
///
/// This is retained Memory.
///
/// It is not current Commander State, a navigation target, unfinished return
/// business, an objective, evidence of a physical visit, or authority to act.
/// </summary>
public sealed record RememberedLocation(
    long SystemAddress,
    int? BodyId,
    string? Label,
    DateTimeOffset RememberedAtUtc)
{
    public bool IsBodyScoped =>
        BodyId.HasValue;
}
