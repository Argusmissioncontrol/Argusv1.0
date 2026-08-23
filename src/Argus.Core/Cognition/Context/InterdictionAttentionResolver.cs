using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Perception;

namespace Argus.Core.Cognition.Context;

/// <summary>
/// FM-006.
///
/// Resolves whether verified-current Elite Status evidence establishes
/// an active interdiction as a current Safety attention concern.
///
/// This is current Context, not transition detection.
///
/// It is deliberately separate from AutonomousAttentionResolver because that
/// resolver owns novelty / repeat suppression for autonomous communication.
///
/// A previously acknowledged warning may remain operationally relevant even
/// when no new autonomous warning should be emitted.
///
/// Result semantics:
///
/// - null:
///     ARGUS lacks verified-current evidence and must not claim either active
///     or inactive interdiction;
///
/// - AutonomousAttentionResolution.None:
///     verified-current Status explicitly does not report an active
///     interdiction;
///
/// - Safety / ActiveInterdiction:
///     verified-current Status reports that the Commander is being
///     interdicted.
///
/// This resolver does not:
///
/// - perform Judgement;
/// - decide whether ARGUS speaks;
/// - interpret Commander language;
/// - create persistent State or Memory;
/// - generate dialogue;
/// - infer broader danger from absence of the interdiction flag.
/// </summary>
public sealed class InterdictionAttentionResolver
{
    public AutonomousAttentionResolution? Resolve(
        EliteStatus? status,
        EliteStatusFreshnessContext statusFreshness)
    {
        ArgumentNullException.ThrowIfNull(
            statusFreshness);


        if (
            status is null ||
            !statusFreshness.HasSnapshot ||
            !statusFreshness.IsFresh
        )
        {
            return null;
        }


        if (!status.BeingInterdictedActive)
        {
            return
                AutonomousAttentionResolution.None;
        }


        return new AutonomousAttentionResolution(
            Attention:
                AttentionTarget.Safety,
            Reason:
                AutonomousAttentionReason.ActiveInterdiction);
    }
}