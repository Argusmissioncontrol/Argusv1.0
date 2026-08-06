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
// Accepted bounded scenarios:
//
// Canopy breach:
// new authoritative CockpitBreached observation -> Safety.
//
// This first canopy slice treats CockpitBreached as an authoritative occurrence.
//
// It deliberately does not invent:
//
// - remaining ship oxygen;
// - persistent canopy state;
// - a recovery condition;
// - repair success from RebootRepair or docking.
//
// A newly reported canopy breach takes primary attention over the currently
// bounded low-fuel and thermal concerns when they occur in the same cognitive
// cycle.
//
// Low fuel:
// verified LowFuelWarning -> Safety.
//
// Low-fuel deterioration:
// active low fuel + first new HeatDamage -> renewed Safety.
//
// Thermal onset:
// current overheating + first valid thermal evidence -> ShipCondition.
//
// Sustained thermal context:
// current overheating + newly crossed sustained threshold -> ShipCondition.
//
// Persistent thermal context:
// current overheating + newly crossed persistent threshold -> ShipCondition.
//
// Thermal deterioration:
// current overheating + first new HeatDamage during that thermal episode
// -> Safety because actual overheating is now factually causing damage.
//
// Important boundaries:
//
// - persistence does not itself become Guardian;
// - HeatDamage without current thermal evidence is not promoted by the thermal
//   rule;
// - repeated HeatDamage during one unresolved thermal episode does not spam;
// - a recognised factual thermal-damage condition suppresses later lower-level
//   sustained/persistent reminders in the same unresolved thermal episode;
// - factual cooling resets thermal recognition;
// - null Status preserves recognition because unknown is not recovery;
// - Safety takes precedence over ordinary ShipCondition significance;
// - the existing combined low-fuel + HeatDamage reason takes precedence when
//   that accepted scenario also applies, unless a new CockpitBreached
//   occurrence claims the acute primary focus.
//
// This is session-lifetime contextual state only.
// It is not persistent Memory or communication history.
// -----------------------------------------------------------------------------

public sealed class AutonomousAttentionResolver
{
    private bool _heatDamageEscalationRecognizedDuringLowFuel;

    private bool _overHeatingConcernRecognized;

    private bool _thermalHeatDamageRecognized;

    public AutonomousAttentionResolution Resolve(
        IReadOnlyList<Observation> observations,
        bool? lowFuelActive = false,
        bool? overHeatingActive = false,
        ThermalConditionContext? thermalContext = null)
    {
        ArgumentNullException.ThrowIfNull(
            observations);

        bool canopyBreachedObserved =
            false;

        bool lowFuelWarningObserved =
            false;

        bool heatDamageObserved =
            false;

        bool overHeatingEvidenceObserved =
            false;

        foreach (Observation observation in observations)
        {
            if (observation.EventName.Equals(
                    "CockpitBreached",
                    StringComparison.Ordinal))
            {
                canopyBreachedObserved =
                    true;
            }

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

        // Only factual low-fuel recovery resets the bounded low-fuel
        // deterioration episode.
        if (lowFuelActive == false)
        {
            _heatDamageEscalationRecognizedDuringLowFuel =
                false;
        }

        // Only factual cooling resets thermal episode recognition.
        //
        // null means unknown, not cooled.
        if (overHeatingActive == false)
        {
            _overHeatingConcernRecognized =
                false;

            _thermalHeatDamageRecognized =
                false;
        }

        // -----------------------------------------------------------------
        // Acute Safety precedence: newly reported canopy breach.
        //
        // No persistent canopy state is created here.
        //
        // The journal observation itself is the authoritative fact this
        // bounded scenario reacts to.
        // -----------------------------------------------------------------

        if (canopyBreachedObserved)
        {
            return new AutonomousAttentionResolution(
                Attention:
                    AttentionTarget.Safety,
                Reason:
                    AutonomousAttentionReason.CanopyBreached);
        }

        // -----------------------------------------------------------------
        // Safety precedence: initial low fuel.
        // -----------------------------------------------------------------

        if (lowFuelWarningObserved)
        {
            if (overHeatingActive == true &&
                overHeatingEvidenceObserved)
            {
                _overHeatingConcernRecognized =
                    true;
            }

            _heatDamageEscalationRecognizedDuringLowFuel =
                heatDamageObserved;

            if (heatDamageObserved)
            {
                if (overHeatingActive == true)
                {
                    _overHeatingConcernRecognized =
                        true;

                    _thermalHeatDamageRecognized =
                        true;
                }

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

        // -----------------------------------------------------------------
        // Safety precedence: worsening existing low-fuel condition.
        // -----------------------------------------------------------------

        if (lowFuelActive == true &&
            heatDamageObserved &&
            !_heatDamageEscalationRecognizedDuringLowFuel)
        {
            _heatDamageEscalationRecognizedDuringLowFuel =
                true;

            if (overHeatingActive == true)
            {
                _overHeatingConcernRecognized =
                    true;

                _thermalHeatDamageRecognized =
                    true;
            }

            return new AutonomousAttentionResolution(
                Attention:
                    AttentionTarget.Safety,
                Reason:
                    AutonomousAttentionReason.WorseningLowFuelHeatDamage);
        }

        // -----------------------------------------------------------------
        // Thermal deterioration.
        //
        // This rule requires BOTH:
        //
        // - a new factual HeatDamage observation; and
        // - current positive Status evidence that overheating remains active.
        //
        // HeatDamage without current thermal evidence does not enter this
        // branch.
        // -----------------------------------------------------------------

        if (overHeatingActive == true &&
            heatDamageObserved &&
            !_thermalHeatDamageRecognized)
        {
            _thermalHeatDamageRecognized =
                true;

            _overHeatingConcernRecognized =
                true;

            return new AutonomousAttentionResolution(
                Attention:
                    AttentionTarget.Safety,
                Reason:
                    AutonomousAttentionReason.OverHeatingCausingDamage);
        }

        // Once factual thermal damage has been recognised, do not later
        // downgrade the same unresolved episode into lower-significance
        // persistence narration.
        if (overHeatingActive == true &&
            !_thermalHeatDamageRecognized &&
            thermalContext?.BecamePersistent == true)
        {
            _overHeatingConcernRecognized =
                true;

            return new AutonomousAttentionResolution(
                Attention:
                    AttentionTarget.ShipCondition,
                Reason:
                    AutonomousAttentionReason.PersistentOverHeating);
        }

        if (overHeatingActive == true &&
            !_thermalHeatDamageRecognized &&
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