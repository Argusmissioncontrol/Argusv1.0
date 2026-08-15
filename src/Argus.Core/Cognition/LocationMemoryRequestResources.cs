using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Perception;
using Argus.Core.Memory;

namespace Argus.Core.Cognition;

/// <summary>
/// Operation LOCATION MEMORY COGNITION:
///
/// Groups the externally owned resources that may be required while Cognition
/// handles one bounded location-Memory request.
///
/// This type owns none of these resources.
///
/// It does not interpret Commander language, establish factual truth, own
/// Memory semantics, persist data, perform Judgement, communicate, or grant
/// authority.
///
/// The bundle exists because multiple proven location-Memory capabilities now
/// share request-time evidence while retaining separate semantic owners.
///
/// It is deliberately not a generic Memory manager or service container.
/// </summary>
public sealed record LocationMemoryRequestResources(
    DurableReturnLocationMemory? ReturnLocationMemory,
    DurableRememberedLocationMemory? RememberedLocationMemory,
    EliteStatus? Status,
    EliteStatusFreshnessContext StatusFreshness,
    DateTimeOffset RequestAtUtc);
