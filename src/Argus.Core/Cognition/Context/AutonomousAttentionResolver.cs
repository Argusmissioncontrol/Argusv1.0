using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Context;

// -----------------------------------------------------------------------------
// Operation COGNITION
//
// Resolves judgement-relevant autonomous attention from understood evidence.
//
// This is not Judgement.
//
// It identifies which concern currently deserves primary cognitive attention.
// Judgement remains responsible for deciding what ARGUS should do about it.
//
// Accepted scenarios:
//
// FM-013:
// verified low-fuel warning -> Safety attention.
//
// Deteriorating-condition scenario:
// low fuel remains active + first new HeatDamage evidence
// -> Safety attention again because the operational situation has worsened.
//
// Repeated HeatDamage during the same unresolved low-fuel episode does not
// repeatedly claim Safety attention.
//
// Once low fuel clears, the bounded escalation state resets.
//
// HeatDamage alone is deliberately NOT promoted by this scenario.
//
// This is session-lifetime contextual state only.
// It is not persistent Memory and it is not communication history.
// -----------------------------------------------------------------------------

public sealed class AutonomousAttentionResolver
{
    private bool _heatDamageEscalationRecognizedDuringLowFuel;

    public AttentionTarget Resolve(
        IReadOnlyList<Observation> observations,
        bool lowFuelActive = false)
    {
        ArgumentNullException.ThrowIfNull(
            observations);

        bool lowFuelWarningObserved =
            false;

        bool heatDamageObserved =
            false;

        foreach (Observation observation in observations)
        {
            if (observation.EventName.Equals(
                    "LowFuelWarning",
                    StringComparison.Ordinal))
            {
                lowFuelWarningObserved =
                    true;
            }

            if (observation.EventName.Equals(
                    "HeatDamage",
                    StringComparison.Ordinal))
            {
                heatDamageObserved =
                    true;
            }
        }

        if (!lowFuelActive)
        {
            _heatDamageEscalationRecognizedDuringLowFuel =
                false;
        }

        if (lowFuelWarningObserved)
        {
            // If HeatDamage arrived in the same polling cycle as the initial
            // low-fuel warning, the first Guardian judgement already covers
            // that deteriorated condition. Do not immediately re-escalate on
            // another HeatDamage event from the same episode.
            _heatDamageEscalationRecognizedDuringLowFuel =
                heatDamageObserved;

            return AttentionTarget.Safety;
        }

        if (lowFuelActive &&
            heatDamageObserved &&
            !_heatDamageEscalationRecognizedDuringLowFuel)
        {
            _heatDamageEscalationRecognizedDuringLowFuel =
                true;

            return AttentionTarget.Safety;
        }

        return AttentionTarget.None;
    }
}