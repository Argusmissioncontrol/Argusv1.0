namespace Argus.Core.Cognition.Concepts;

/// <summary>
/// Operation CONTEXT:
///
/// Represents an occurrence perceived from authoritative
/// external evidence.
///
/// Observation preserves what was reported and when it
/// occurred without assigning contextual meaning,
/// operational judgement, or communication intent.
///
/// RawData retains the source evidence so later cognition
/// can extract factual Evidence without requiring Perception
/// to interpret it.
///
/// Observations are not authoritative Commander State.
/// </summary>
public sealed record Observation(
    string EventName,
    DateTimeOffset Timestamp,
    string RawData);