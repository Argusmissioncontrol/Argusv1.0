namespace Argus.Core.Cognition.Understanding;

/// <summary>
/// Describes which biological survey fact became newly meaningful.
///
/// This is Understanding vocabulary.
///
/// It does not decide whether ARGUS should communicate.
/// </summary>
public enum BiologicalSurveyUpdateKind
{
    BiologicalSignalsObserved,
    SurveyedGenusesConfirmed
}