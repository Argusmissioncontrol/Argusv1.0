namespace Argus.MissionControl.Cognition;

/// <summary>
/// Operation JUDGEMENT:
///
/// Represents the completed result of a judgement.
///
/// — It intentionally contains no dialogue.
///
/// — Expression systems are responsible for deciding
/// how the judgement is communicated.
///
/// The Judgement Engine decides.
///
/// Presentation expresses.
/// </summary>
public sealed record JudgementResult(
    JudgementOutcome Outcome,
    BehaviourMode Behaviour,
    bool ShouldCommunicate,
    bool RequiresImmediateAttention);