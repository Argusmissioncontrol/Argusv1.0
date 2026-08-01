namespace Argus.Core.Cognition.Concepts;

/// <summary>
/// Operation COGNITIVE PIPELINE:
///
/// Represents the outcome returned by ARGUS Cognition.
///
/// A cognitive result may contain communication for the Commander,
/// an operational judgement, or both when future accepted scenarios
/// prove that combination necessary.
///
/// This contract does not execute actions and does not own
/// presentation.
/// </summary>
public sealed record CognitivePipelineResult(
    string? Communication,
    JudgementResult? Judgement);