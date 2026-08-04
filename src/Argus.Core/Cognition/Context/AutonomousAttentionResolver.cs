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
// Repeated HeatWarning evidence during the same unresolved overheating episode
// does not repeatedly claim attention.
//
// Once overheating clears, the bounded thermal concern resets.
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
        bool lowFuelActive = false,
        bool overHeatingActive = false)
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

        if (!lowFuelActive)
        {
            _heatDamageEscalationRecognizedDuringLowFuel =
                false;
        }

        if (!overHeatingActive)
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

        if (lowFuelActive &&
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

        if (overHeatingEvidenceObserved &&
            !_overHeatingConcernRecognized)
        {
            _overHeatingConcernRecognized =
                true;

            return AttentionTarget.ShipCondition;
        }

        return AttentionTarget.None;
    }
}