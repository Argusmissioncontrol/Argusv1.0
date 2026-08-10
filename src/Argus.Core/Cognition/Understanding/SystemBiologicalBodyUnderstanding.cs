namespace Argus.Core.Cognition.Understanding;

/// <summary>
/// Biological World Knowledge about one body as included in a completed
/// system-level biological survey Understanding.
///
/// This is not current-body State.
/// It is not Commander intent.
/// It does not perform Judgement or communication.
/// </summary>
public sealed record SystemBiologicalBodyUnderstanding(
    BodyBiologyKey BodyKey,
    string BodyName,
    int? BiologicalSignalCount,
    IReadOnlyList<SurveyedBiologicalGenus> SurveyedGenuses);