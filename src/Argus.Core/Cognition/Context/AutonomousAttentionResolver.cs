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

    public AttentionTarget Resolve(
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

        // Only positive factual evidence of recovery may reset the bounded
        // low-fuel deterioration episode.
        //
        // null means the current Status fact is unavailable, not false.
        if (lowFuelActive == false)
        {
            _heatDamageEscalationRecognizedDuringLowFuel =
                false;
        }

        // Only positive factual evidence that overheating has cleared may
        // re-arm the thermal concern.
        //
        // null preserves the existing recognition state.
        if (overHeatingActive == false)
        {
            _overHeatingConcernRecognized =
                false;
        }

        if (lowFuelWarningObserved)
        {
            // Safety owns primary attention when low fuel and thermal evidence
            // arrive together. Record any thermal onset so the same condition
            // is not narrated again as a lower-priority concern next cycle.
            if (overHeatingEvidenceObserved)
            {
                _overHeatingConcernRecognized =
                    true;
            }

            // If HeatDamage arrived in the same polling cycle as the initial
            // low-fuel warning, the first Guardian judgement already covers
            // that deteriorated condition. Do not immediately re-escalate on
            // another HeatDamage event from the same episode.
            _heatDamageEscalationRecognizedDuringLowFuel =
                heatDamageObserved;

            if (heatDamageObserved)
            {
                _overHeatingConcernRecognized =
                    true;
            }

            return AttentionTarget.Safety;
        }

        if (lowFuelActive == true &&
            heatDamageObserved &&
            !_heatDamageEscalationRecognizedDuringLowFuel)
        {
            _heatDamageEscalationRecognizedDuringLowFuel =
                true;

            // Actual heat damage has already progressed beyond the ordinary
            // overheating concern. Do not later emit a lower-priority thermal
            // observation from the same unresolved condition.
            _overHeatingConcernRecognized =
                true;

            return AttentionTarget.Safety;
        }

        if (overHeatingActive == true &&
            thermalContext?.BecameSustained == true)
        {
            // Context has established a new fact:
            // this same positively observed overheating interval has persisted
            // long enough to cross ARGUS's configured contextual threshold.
            //
            // This remains ShipCondition attention. Persistence is evidence,
            // not an automatic declaration of greater danger.
            _overHeatingConcernRecognized =
                true;

            return AttentionTarget.ShipCondition;
        }

        if (overHeatingActive == true &&
            overHeatingEvidenceObserved &&
            !_overHeatingConcernRecognized)
        {
            _overHeatingConcernRecognized =
                true;

            return AttentionTarget.ShipCondition;
        }

        return AttentionTarget.None;
    }
}