namespace Argus.Core.Cognition.Understanding;

/// <summary>
/// ARGUS's understanding of a freshly observed biological survey update.
///
/// The fresh Observation establishes that something just happened.
///
/// BiologicalSurveyKnowledge supplies the accepted World Knowledge.
///
/// This does not establish the Commander's current body.
/// This does not perform Judgement or communication.
/// </summary>
public sealed record BiologicalSurveyUpdateUnderstanding(
    BiologicalSurveyUpdateKind Kind,
    BodyBiologyKey BodyKey,
    string BodyName,
    int? BiologicalSignalCount,
    IReadOnlyList<SurveyedBiologicalGenus> SurveyedGenuses);