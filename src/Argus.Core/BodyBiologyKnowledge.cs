namespace Argus.Core;

/// <summary>
/// Stable Elite body identity used by biological World Knowledge.
///
/// Body names are presentation-friendly labels.
///
/// SystemAddress + BodyID are the authoritative correlation key.
/// </summary>
public readonly record struct BodyBiologyKey(
    long SystemAddress,
    int BodyId);


/// <summary>
/// A genus Frontier has reported for a surveyed body.
///
/// Raw identity is preserved even when ARGUS does not yet possess a semantic
/// ExobiologyGenus mapping for that biological identity.
/// </summary>
public sealed record SurveyedBiologicalGenus(
    string GenusId,
    string Genus,
    ExobiologyGenus GenusType);


/// <summary>
/// Accumulated biological survey Knowledge about one Elite body.
///
/// This is World Knowledge.
///
/// It is not Commander-held Genetic Sampler state.
/// It is not biological prediction.
/// It is not Presentation.
///
/// FSS biological signal count establishes biological interest.
///
/// SAASignalsFound may additionally establish survey-confirmed genus presence.
///
/// Signal-count evidence and genus evidence keep independent observation times
/// so stale journal replay cannot downgrade a newer fact.
///
/// Durable recovery across an ARGUS process restart is a separate persistence
/// concern and is not claimed by this type.
/// </summary>
public sealed record BodyBiologyKnowledge(
    BodyBiologyKey Key,
    string BodyName,
    int? BiologicalSignalCount,
    DateTimeOffset? BiologicalSignalObservedAtUtc,
    DateTimeOffset? BiologicalSignalChangedAtUtc,
    IReadOnlyList<SurveyedBiologicalGenus> SurveyedGenuses,
    DateTimeOffset? SurveyedGenusesObservedAtUtc,
    DateTimeOffset? SurveyedGenusesChangedAtUtc)
{
    public bool HasBiologicalSignalEvidence =>
        BiologicalSignalCount.HasValue;

    public bool HasSurveyedGenusEvidence =>
        SurveyedGenuses.Count > 0;
}