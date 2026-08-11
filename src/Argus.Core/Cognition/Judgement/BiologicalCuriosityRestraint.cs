using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;

namespace Argus.Core.Cognition.Judgement;

// -----------------------------------------------------------------------------
// Operation COGNITION
//
// FM-023 through FM-027.
//
// Maintains the smallest process-local behavioural state required to keep
// biological curiosity from becoming repetitive narration.
//
// This component owns:
//
// - the strongest biological-curiosity band ARGUS has already acknowledged
//   during the current ARGUS process/session;
// - at most one strongest still-unacknowledged deferred curiosity candidate.
//
// It does NOT:
//
// - establish biological facts;
// - classify raw biological signal counts;
// - read telemetry;
// - persist durable Commander Memory;
// - maintain a chronological announcement queue;
// - use cooldown timers;
// - decide generic safety precedence;
// - generate dialogue;
// - perform speech synthesis.
//
// JudgementEngine remains deterministic for the current understood context.
//
// This component applies the additional biological session discipline earned by
// Flight Manual scenarios FM-023 through FM-027.
// -----------------------------------------------------------------------------

public sealed class BiologicalCuriosityRestraint
{
    private BiologicalCuriosityBand _highestAcknowledgedBand =
        BiologicalCuriosityBand.None;


    private PendingBiologicalCuriosity? _pending;


    public JudgementResult Apply(
        AutonomousJudgementContext context,
        JudgementResult provisionalJudgement)
    {
        ArgumentNullException.ThrowIfNull(
            context);

        ArgumentNullException.ThrowIfNull(
            provisionalJudgement);


        BiologicalCuriosityBand band =
            GetBiologicalCuriosityBand(
                context.AttentionReason);


        // This restraint owns only biological curiosity.
        //
        // Safety, ShipCondition and every other autonomous cognition domain
        // retain the generic Judgement result unchanged.

        if (
            band ==
            BiologicalCuriosityBand.None)
        {
            return provisionalJudgement;
        }


        // Sparse biological richness is understood but does not consume
        // acknowledgement state and cannot become a deferred communication
        // candidate under the current Flight Manual contract.

        if (
            band ==
            BiologicalCuriosityBand.Sparse)
        {
            return provisionalJudgement;
        }


        // FM-024:
        //
        // Equal or weaker biological curiosity has already been acknowledged.
        //
        // New world Knowledge remains valid, but its conversational meaning is
        // no longer novel enough to consume the Commander's attention.

        if (
            band <=
            _highestAcknowledgedBand)
        {
            return SilentObservation();
        }


        // FM-026:
        //
        // Generic Judgement has decided this noteworthy observation should be
        // deferred because ordinary communication is currently unsuitable.
        //
        // Deferred does NOT mean acknowledged.
        //
        // Retain only the strongest still-unacknowledged candidate.

        if (
            provisionalJudgement.Outcome ==
            JudgementOutcome.Defer)
        {
            RetainPending(
                context,
                band);


            return provisionalJudgement;
        }


        // FM-023 / FM-025:
        //
        // Generic Judgement has semantically chosen to communicate this
        // biological curiosity.
        //
        // This is the acknowledgement boundary.
        //
        // Audio-device success is deliberately irrelevant here. Expression and
        // speech synthesis are downstream of ARGUS-owned Judgement.

        if (
            provisionalJudgement.Outcome ==
                JudgementOutcome.Communicate &&
            provisionalJudgement.ShouldCommunicate)
        {
            _highestAcknowledgedBand =
                band;


            ClearPendingAtOrBelow(
                band);


            return provisionalJudgement;
        }


        return provisionalJudgement;
    }


    public AutonomousJudgementContext? ResolvePending(
        CommanderAvailability availability)
    {
        // FM-026:
        //
        // Pending ordinary curiosity is reconsidered only when the Commander
        // has become suitable for ordinary autonomous communication.
        //
        // The existing Mission Control cognition cadence supplies that later
        // availability change. No timer belongs here.

        if (
            availability !=
            CommanderAvailability.Available)
        {
            return null;
        }


        PendingBiologicalCuriosity? pending =
            _pending;


        if (pending is null)
        {
            return null;
        }


        // A pending candidate may have become obsolete because a stronger or
        // equal biological band was acknowledged by another accepted
        // communication before this reconsideration point.

        if (
            pending.Band <=
            _highestAcknowledgedBand)
        {
            _pending =
                null;


            return null;
        }


        return pending.Context with
        {
            Availability =
                availability
        };
    }


    private void RetainPending(
        AutonomousJudgementContext context,
        BiologicalCuriosityBand band)
    {
        // Never retain something ARGUS has already acknowledged.

        if (
            band <=
            _highestAcknowledgedBand)
        {
            return;
        }


        // At most one pending candidate exists.
        //
        // A stronger candidate replaces a weaker candidate.
        // An equal or weaker candidate does not manufacture a backlog.

        if (
            _pending is not null &&
            _pending.Band >=
                band)
        {
            return;
        }


        _pending =
            new PendingBiologicalCuriosity(
                Context:
                    context,
                Band:
                    band);
    }


    private void ClearPendingAtOrBelow(
        BiologicalCuriosityBand acknowledgedBand)
    {
        if (
            _pending is null)
        {
            return;
        }


        if (
            _pending.Band <=
            acknowledgedBand)
        {
            _pending =
                null;
        }
    }


    private static BiologicalCuriosityBand GetBiologicalCuriosityBand(
        AutonomousAttentionReason reason)
    {
        return reason switch
        {
            AutonomousAttentionReason
                .SparseBiologicalSignalCount =>
                    BiologicalCuriosityBand.Sparse,

            AutonomousAttentionReason
                .InterestingBiologicalSignalCount =>
                    BiologicalCuriosityBand.Interesting,

            AutonomousAttentionReason
                .StrongBiologicalSignalCount =>
                    BiologicalCuriosityBand.Strong,

            AutonomousAttentionReason
                .NoteworthyBiologicalSignalCount =>
                    BiologicalCuriosityBand.Highest,

            _ =>
                BiologicalCuriosityBand.None
        };
    }


    private static JudgementResult SilentObservation()
    {
        return new JudgementResult(
            Outcome:
                JudgementOutcome.Observe,
            Behaviour:
                BehaviourMode.Observer,
            ShouldCommunicate:
                false,
            RequiresImmediateAttention:
                false);
    }


    private sealed record PendingBiologicalCuriosity(
        AutonomousJudgementContext Context,
        BiologicalCuriosityBand Band);


    private enum BiologicalCuriosityBand
    {
        None =
            0,

        Sparse =
            1,

        Interesting =
            2,

        Strong =
            3,

        Highest =
            4
    }
}