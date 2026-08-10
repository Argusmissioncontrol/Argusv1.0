namespace Argus.Core;

/// <summary>
/// Accepted World Knowledge that Frontier has reported all bodies in one
/// system as found.
///
/// SystemAddress is the authoritative system correlation key.
///
/// This is system survey Knowledge.
///
/// It is not biological Knowledge.
/// It does not establish Commander intent.
/// It does not perform Judgement or communication.
/// </summary>
public sealed record SystemSurveyCompletionKnowledge(
    long SystemAddress,
    string SystemName,
    int BodyCount,
    DateTimeOffset? CompletedObservedAtUtc,
    DateTimeOffset? CompletedChangedAtUtc);
    