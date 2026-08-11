using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;

namespace Argus.Core.Tests.Cognition;

// -----------------------------------------------------------------------------
// Operation COGNITION
//
// FM-023 through FM-027.
//
// Protects process-local biological curiosity restraint:
//
// - first meaningful curiosity may communicate;
// - an already-acknowledged equivalent band becomes silent;
// - materially stronger curiosity may communicate once;
// - deferred curiosity is not treated as acknowledged;
// - at most one strongest unacknowledged deferred candidate is retained;
// - later suitable availability can reconsider that candidate;
// - Sparse remains silent;
// - generic non-biological autonomous Judgement remains untouched.
//
// This is behavioural session state.
//
// It is not durable Commander Memory.
// It is not a queue.
// It is not timer-based re-arming.
// -----------------------------------------------------------------------------

public sealed class BiologicalCuriosityRestraintTests
{
    private readonly JudgementEngine _judgementEngine =
        new();


    [Fact]
    public void FirstInteresting_WhenAvailable_Communicates_ThenSameBandIsSilent()
    {
        // FM-023:
        //
        // The first Interesting result during a suitable quiet moment
        // may be acknowledged.

        var restraint =
            new BiologicalCuriosityRestraint();


        AutonomousJudgementContext firstContext =
            BiologicalContext(
                AutonomousAttentionReason
                    .InterestingBiologicalSignalCount,
                CommanderAvailability.Available);


        JudgementResult firstResult =
            ApplyGenericJudgement(
                restraint,
                firstContext);


        Assert.Equal(
            JudgementOutcome.Communicate,
            firstResult.Outcome);

        Assert.Equal(
            BehaviourMode.Crewmate,
            firstResult.Behaviour);

        Assert.True(
            firstResult.ShouldCommunicate);


        // FM-024:
        //
        // A later Interesting result is new world Knowledge,
        // but not new conversational meaning.

        AutonomousJudgementContext repeatedContext =
            BiologicalContext(
                AutonomousAttentionReason
                    .InterestingBiologicalSignalCount,
                CommanderAvailability.Available);


        JudgementResult repeatedResult =
            ApplyGenericJudgement(
                restraint,
                repeatedContext);


        Assert.Equal(
            JudgementOutcome.Observe,
            repeatedResult.Outcome);

        Assert.Equal(
            BehaviourMode.Observer,
            repeatedResult.Behaviour);

        Assert.False(
            repeatedResult.ShouldCommunicate);
    }


    [Fact]
    public void StrongerBand_AfterAcknowledgement_CommunicatesOnce()
    {
        // FM-025:
        //
        // Interesting
        //     ->
        // Strong
        //
        // is meaningful escalation.

        var restraint =
            new BiologicalCuriosityRestraint();


        _ =
            ApplyGenericJudgement(
                restraint,
                BiologicalContext(
                    AutonomousAttentionReason
                        .InterestingBiologicalSignalCount,
                    CommanderAvailability.Available));


        JudgementResult strongResult =
            ApplyGenericJudgement(
                restraint,
                BiologicalContext(
                    AutonomousAttentionReason
                        .StrongBiologicalSignalCount,
                    CommanderAvailability.Available));


        Assert.Equal(
            JudgementOutcome.Communicate,
            strongResult.Outcome);

        Assert.True(
            strongResult.ShouldCommunicate);


        // The same Strong band has now been acknowledged.

        JudgementResult repeatedStrongResult =
            ApplyGenericJudgement(
                restraint,
                BiologicalContext(
                    AutonomousAttentionReason
                        .StrongBiologicalSignalCount,
                    CommanderAvailability.Available));


        Assert.Equal(
            JudgementOutcome.Observe,
            repeatedStrongResult.Outcome);

        Assert.False(
            repeatedStrongResult.ShouldCommunicate);


        // A later move to the highest current band is another
        // material escalation.

        JudgementResult highestResult =
            ApplyGenericJudgement(
                restraint,
                BiologicalContext(
                    AutonomousAttentionReason
                        .NoteworthyBiologicalSignalCount,
                    CommanderAvailability.Available));


        Assert.Equal(
            JudgementOutcome.Communicate,
            highestResult.Outcome);

        Assert.True(
            highestResult.ShouldCommunicate);
    }


    [Fact]
    public void DeferredInteresting_IsNotAcknowledged_AndCanBeReconsideredLater()
    {
        // FM-026:
        //
        // Noteworthy curiosity while the Commander is Limited
        // is worth retaining, but has not been acknowledged yet.

        var restraint =
            new BiologicalCuriosityRestraint();


        AutonomousJudgementContext limitedContext =
            BiologicalContext(
                AutonomousAttentionReason
                    .InterestingBiologicalSignalCount,
                CommanderAvailability.Limited);


        JudgementResult deferredResult =
            ApplyGenericJudgement(
                restraint,
                limitedContext);


        Assert.Equal(
            JudgementOutcome.Defer,
            deferredResult.Outcome);

        Assert.False(
            deferredResult.ShouldCommunicate);


        // Remaining Limited is not a suitable reconsideration moment.

        Assert.Null(
            restraint.ResolvePending(
                CommanderAvailability.Limited));


        // Later availability may reconsider the one retained candidate.

        AutonomousJudgementContext reconsideredContext =
            Assert.IsType<AutonomousJudgementContext>(
                restraint.ResolvePending(
                    CommanderAvailability.Available));


        Assert.Equal(
            AutonomousAttentionReason
                .InterestingBiologicalSignalCount,
            reconsideredContext.AttentionReason);

        Assert.Equal(
            CommanderAvailability.Available,
            reconsideredContext.Availability);


        JudgementResult reconsideredResult =
            ApplyGenericJudgement(
                restraint,
                reconsideredContext);


        Assert.Equal(
            JudgementOutcome.Communicate,
            reconsideredResult.Outcome);

        Assert.True(
            reconsideredResult.ShouldCommunicate);


        // Successful semantic acknowledgement consumes the pending item.

        Assert.Null(
            restraint.ResolvePending(
                CommanderAvailability.Available));


        // The same band is now acknowledged and should not speak again.

        JudgementResult laterInteresting =
            ApplyGenericJudgement(
                restraint,
                BiologicalContext(
                    AutonomousAttentionReason
                        .InterestingBiologicalSignalCount,
                    CommanderAvailability.Available));


        Assert.Equal(
            JudgementOutcome.Observe,
            laterInteresting.Outcome);

        Assert.False(
            laterInteresting.ShouldCommunicate);
    }


    [Fact]
    public void StrongerDeferredCandidate_ReplacesWeakerPendingCandidate()
    {
        // FM-026:
        //
        // Keep at most one strongest unacknowledged candidate.

        var restraint =
            new BiologicalCuriosityRestraint();


        _ =
            ApplyGenericJudgement(
                restraint,
                BiologicalContext(
                    AutonomousAttentionReason
                        .InterestingBiologicalSignalCount,
                    CommanderAvailability.Limited));


        _ =
            ApplyGenericJudgement(
                restraint,
                BiologicalContext(
                    AutonomousAttentionReason
                        .StrongBiologicalSignalCount,
                    CommanderAvailability.Limited));


        // A later weaker candidate must not replace the retained Strong one.

        _ =
            ApplyGenericJudgement(
                restraint,
                BiologicalContext(
                    AutonomousAttentionReason
                        .InterestingBiologicalSignalCount,
                    CommanderAvailability.Limited));


        AutonomousJudgementContext pending =
            Assert.IsType<AutonomousJudgementContext>(
                restraint.ResolvePending(
                    CommanderAvailability.Available));


        Assert.Equal(
            AutonomousAttentionReason
                .StrongBiologicalSignalCount,
            pending.AttentionReason);
    }


    [Fact]
    public void AlreadyAcknowledgedBand_WhenCommanderLimited_DoesNotBecomePending()
    {
        // FM-024 + FM-026:
        //
        // Defer is useful only for still-unacknowledged curiosity.
        //
        // A repeated equivalent band should not turn into a delayed
        // announcement merely because the Commander happened to be busy.

        var restraint =
            new BiologicalCuriosityRestraint();


        _ =
            ApplyGenericJudgement(
                restraint,
                BiologicalContext(
                    AutonomousAttentionReason
                        .InterestingBiologicalSignalCount,
                    CommanderAvailability.Available));


        JudgementResult repeatedWhileLimited =
            ApplyGenericJudgement(
                restraint,
                BiologicalContext(
                    AutonomousAttentionReason
                        .InterestingBiologicalSignalCount,
                    CommanderAvailability.Limited));


        Assert.Equal(
            JudgementOutcome.Observe,
            repeatedWhileLimited.Outcome);

        Assert.False(
            repeatedWhileLimited.ShouldCommunicate);


        Assert.Null(
            restraint.ResolvePending(
                CommanderAvailability.Available));
    }


    [Fact]
    public void Sparse_RemainsSilent_AndDoesNotConsumeFutureInterestingNovelty()
    {
        // FM-027:
        //
        // Sparse is understood but remains Routine and silent.

        var restraint =
            new BiologicalCuriosityRestraint();


        JudgementResult sparseResult =
            ApplyGenericJudgement(
                restraint,
                BiologicalContext(
                    AutonomousAttentionReason
                        .SparseBiologicalSignalCount,
                    CommanderAvailability.Available));


        Assert.Equal(
            JudgementOutcome.Observe,
            sparseResult.Outcome);

        Assert.False(
            sparseResult.ShouldCommunicate);


        Assert.Null(
            restraint.ResolvePending(
                CommanderAvailability.Available));


        // Sparse must not count as acknowledgement of Interesting curiosity.

        JudgementResult interestingResult =
            ApplyGenericJudgement(
                restraint,
                BiologicalContext(
                    AutonomousAttentionReason
                        .InterestingBiologicalSignalCount,
                    CommanderAvailability.Available));


        Assert.Equal(
            JudgementOutcome.Communicate,
            interestingResult.Outcome);

        Assert.True(
            interestingResult.ShouldCommunicate);
    }


    [Fact]
    public void NonBiologicalAutonomousJudgement_IsNotModified()
    {
        // Biological restraint must not weaken generic Safety precedence.

        var restraint =
            new BiologicalCuriosityRestraint();


        var safetyContext =
            new AutonomousJudgementContext(
                Attention:
                    AttentionTarget.Safety,
                AttentionReason:
                    AutonomousAttentionReason.LowFuel,
                Availability:
                    CommanderAvailability.Limited,
                Significance:
                    AutonomousAttentionSignificance.Noteworthy);


        JudgementResult provisional =
            _judgementEngine.Evaluate(
                safetyContext);


        JudgementResult result =
            restraint.Apply(
                safetyContext,
                provisional);


        Assert.Equal(
            provisional,
            result);

        Assert.Equal(
            JudgementOutcome.Interrupt,
            result.Outcome);

        Assert.True(
            result.ShouldCommunicate);

        Assert.True(
            result.RequiresImmediateAttention);
    }


    private JudgementResult ApplyGenericJudgement(
        BiologicalCuriosityRestraint restraint,
        AutonomousJudgementContext context)
    {
        JudgementResult provisional =
            _judgementEngine.Evaluate(
                context);


        return restraint.Apply(
            context,
            provisional);
    }


    private static AutonomousJudgementContext BiologicalContext(
        AutonomousAttentionReason reason,
        CommanderAvailability availability)
    {
        AutonomousAttentionSignificance significance =
            reason ==
                AutonomousAttentionReason
                    .SparseBiologicalSignalCount
                ? AutonomousAttentionSignificance.Routine
                : AutonomousAttentionSignificance.Noteworthy;


        return new AutonomousJudgementContext(
            Attention:
                AttentionTarget.Environment,
            AttentionReason:
                reason,
            Availability:
                availability,
            Significance:
                significance);
    }
}