namespace Argus.Core.Cognition.Concepts;

/// <summary>
/// Operation CONTEXT:
///
/// Represents contextual meaning established from authoritative
/// State and recent Observations.
///
/// Context does not create parallel Commander State.
/// It evaluates the relationship between what was true,
/// what occurred, and what is true now.
///
/// A resolved Situation describes a circumstance established
/// by that relationship. It does not determine whether ARGUS
/// should react; that remains Judgement's responsibility.
/// </summary>
public sealed record ContextResolution(
    SituationType? Situation,
    CommanderActivity RelevantActivity);