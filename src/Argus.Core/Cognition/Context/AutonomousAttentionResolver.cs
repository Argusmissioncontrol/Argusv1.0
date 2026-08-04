using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Context;

// -----------------------------------------------------------------------------
// Operation COGNITION
//
// Resolves judgement-relevant autonomous attention from understood
// observations.
//
// This is not Judgement.
//
// It identifies what kind of concern an authoritative observation represents.
// Judgement remains responsible for deciding what ARGUS should do about it.
//
// Initial accepted scenario:
// FM-013 - verified low-fuel warning -> Safety attention.
//
// This resolver does not yet arbitrate between multiple competing concerns.
// That capability must be earned by accepted scenarios.
// -----------------------------------------------------------------------------

public sealed class AutonomousAttentionResolver
{
    public AttentionTarget Resolve(
        IReadOnlyList<Observation> observations)
    {
        ArgumentNullException.ThrowIfNull(
            observations);

        foreach (Observation observation in observations)
        {
            if (observation.EventName.Equals(
                    "LowFuelWarning",
                    StringComparison.Ordinal))
            {
                return AttentionTarget.Safety;
            }
        }

        return AttentionTarget.None;
    }
}