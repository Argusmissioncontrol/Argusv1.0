using Argus.Core.Memory;

namespace Argus.Core.Cognition;

/// <summary>
/// Externally owned resources required while Cognition handles one bounded
/// Biological Sweep directive.
///
/// This bundle owns nothing.
///
/// Biological Sweep Memory remains the semantic owner of durable sweep state.
///
/// Cognition decides whether Commander language means Start Biological Sweep.
///
/// Mission Control must not pre-decide that meaning.
/// </summary>
public sealed record BiologicalSweepRequestResources(
    DurableBiologicalSweepMemory Memory,
    DateTimeOffset RequestAtUtc);
