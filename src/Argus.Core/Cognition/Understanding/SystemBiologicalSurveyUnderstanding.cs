namespace Argus.Core.Cognition.Understanding;

/// <summary>
/// ARGUS's system-level biological survey Understanding at the point a
/// semantically new system completion becomes established.
///
/// SystemSurveyKnowledge supplies completion truth.
///
/// BiologicalSurveyKnowledge supplies accepted body-level biological facts.
///
/// This does not determine strategic value, Commander intent, Judgement or
/// communication.
/// </summary>
public sealed record SystemBiologicalSurveyUnderstanding(
    long SystemAddress,
    string SystemName,
    int BodyCount,
    IReadOnlyList<SystemBiologicalBodyUnderstanding> BiologicalBodies);