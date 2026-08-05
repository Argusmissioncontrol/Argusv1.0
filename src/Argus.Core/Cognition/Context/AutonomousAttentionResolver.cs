using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Context;

// -----------------------------------------------------------------------------
// Operation COGNITION
//
// Resolves judgement-relevant autonomous attention from understood evidence.
//
// This is not Judgement.
//
// It identifies which concern currently deserves primary cognitive attention
// and preserves why that attention was claimed.
//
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
// Thermal-condition scenario:
// first recognised overheating evidence
// -> ShipCondition attention.
//
// Sustained thermal-condition scenario:
// continuous positively observed overheating crosses ARGUS's contextual
// persistence threshold
// -> ShipCondition attention once again because the unresolved condition has
//    become newly significant.
//
// Persistence alone does NOT establish a higher danger level.
// It does NOT automatically become Guardian attention.
//
// Repeated HeatWarning evidence during the same unresolved overheating episode
// does not repeatedly claim attention.
//
// A factual false condition resets the corresponding bounded concern.
//
// An unavailable condition is different:
//
// null means current factual status is unknown.
//
// Unknown does not prove recovery and therefore must not re-arm an already
// recognised concern.
//
// Safety attention takes precedence over ordinary ShipCondition attention when
// both are present in the same cognitive cycle.
//
// HeatDamage alone is deliberately NOT promoted to Safety by the thermal
// scenario. The existing low-fuel deterioration scenario remains bounded.
//
// This is session-lifetime contextual state only.
// It is not persistent Memory and it is not communication history.
// -----------------------------------------------------------------------------

public sealed class AutonomousAttentionResolver
{
    private bool _heatDamageEscalationRecognizedDuringLowFuel;

    private bool _overHeatingConcernRecognized;

    public AutonomousAttentionResolution Resolve(
        IReadOnlyList<Observation> observations,
        bool? lowFuelActive = false,
        bool? overHeatingActive = false,
        ThermalConditionContext? thermalContext = null)
    {
        ArgumentNullException.ThrowIfNull(
            observations);

        bool lowFuelWarningObserved =
            false;

        bool heatDamageObserved =
            false;

        bool overHeatingEvidenceObserved =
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

            if (observation.EventName.Equals(
                    "HeatWarning",
                    StringComparison.Ordinal) ||
                observation.EventName.Equals(
                    "OverHeatingStarted",
                    StringComparison.Ordinal))
            {
                overHeatingEvidenceObserved =
                    true;
            }
        }

        // Only factual recovery may reset the bounded low-fuel deterioration
        // episode.
        //
        // null means current Status is unavailable, not false.
        if (lowFuelActive == false)
        {
            _heatDamageEscalationRecognizedDuringLowFuel =
                false;
        }

        // Only factual cooling may re-arm the thermal concern.
        //
        // null preserves recognition state because sensor absence does not
        // prove recovery.
        if (overHeatingActive == false)
        {
            _overHeatingConcernRecognized =
                false;
        }

        if (lowFuelWarningObserved)
        {
            // Safety owns primary attention when low fuel and thermal evidence
            // arrive together.
            //
            // Record thermal onset so the same condition is not narrated again
            // as a lower-priority concern next cycle.
            if (overHeatingEvidenceObserved)
            {
                _overHeatingConcernRecognized =
                    true;
            }

            // If HeatDamage arrived in the same polling cycle as the initial
            // low-fuel warning, that first Guardian judgement already covers
            // the deteriorated condition.
            _heatDamageEscalationRecognizedDuringLowFuel =
                heatDamageObserved;

            if (heatDamageObserved)
            {
                _overHeatingConcernRecognized =
                    true;

                return new AutonomousAttentionResolution(
                    Attention:
                        AttentionTarget.Safety,
                    Reason:
                        AutonomousAttentionReason.WorseningLowFuelHeatDamage);
            }

            return new AutonomousAttentionResolution(
                Attention:
                    AttentionTarget.Safety,
                Reason:
                    AutonomousAttentionReason.LowFuel);
        }

        if (lowFuelActive == true &&
            heatDamageObserved &&
            !_heatDamageEscalationRecognizedDuringLowFuel)
        {
            _heatDamageEscalationRecognizedDuringLowFuel =
                true;

            // Actual heat damage has progressed beyond the ordinary thermal
            // concern in this accepted low-fuel deterioration scenario.
            _overHeatingConcernRecognized =
                true;

            return new AutonomousAttentionResolution(
                Attention:
                    AttentionTarget.Safety,
                Reason:
                    AutonomousAttentionReason.WorseningLowFuelHeatDamage);
        }

        if (overHeatingActive == true &&
            thermalContext?.BecameSustained == true)
        {
            _overHeatingConcernRecognized =
                true;

            return new AutonomousAttentionResolution(
                Attention:
                    AttentionTarget.ShipCondition,
                Reason:
                    AutonomousAttentionReason.SustainedOverHeating);
        }

        if (overHeatingActive == true &&
            overHeatingEvidenceObserved &&
            !_overHeatingConcernRecognized)
        {
            _overHeatingConcernRecognized =
                true;

            return new AutonomousAttentionResolution(
                Attention:
                    AttentionTarget.ShipCondition,
                Reason:
                    AutonomousAttentionReason.OverHeatingStarted);
        }

        return AutonomousAttentionResolution.None;
    }
}