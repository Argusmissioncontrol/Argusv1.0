using Argus.Core;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;
using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Tests.Cognition;

// -----------------------------------------------------------------------------
// Operation COGNITION
//
// Completed-system biological Understanding -> autonomous Judgement input.
//
// These tests protect:
//
// - no biology does not manufacture curiosity;
// - sparse biology may be understood without being spoken;
// - biological richness may become communication-eligible;
// - richness grading uses the strongest single body rather than summing bodies;
// - curiosity still respects Commander availability;
// - biological richness alone does not grant strategic authority.
// -----------------------------------------------------------------------------

public sealed class SystemBiologicalSurveyJudgementContextResolverTests
{
    [Fact]
    public void Resolve_NoKnownBiologicalBodies_IsRoutineSystemCompletion()
    {
        var resolver =
            new SystemBiologicalSurveyJudgementContextResolver();


        AutonomousJudgementContext context =
            resolver.Resolve(
                SurveyWithoutBiology(),
                CommanderAvailability.Available);


        Assert.Equal(
            AttentionTarget.Environment,
            context.Attention);

        Assert.Equal(
            AutonomousAttentionReason.SystemSurveyCompleted,
            context.AttentionReason);

        Assert.Equal(
            AutonomousAttentionSignificance.Routine,
            context.Significance);

        Assert.Equal(
            CommanderAvailability.Available,
            context.Availability);
    }


    [Fact]
    public void Resolve_OneBiologicalSignal_IsSparseButRoutine()
    {
        var resolver =
            new SystemBiologicalSurveyJudgementContextResolver();


        AutonomousJudgementContext context =
            resolver.Resolve(
                SurveyWithSignalCounts(
                    1),
                CommanderAvailability.Available);


        Assert.Equal(
            AutonomousAttentionReason.SparseBiologicalSignalCount,
            context.AttentionReason);

        Assert.Equal(
            AutonomousAttentionSignificance.Routine,
            context.Significance);
    }


    [Fact]
    public void Resolve_TwoBiologicalSignals_IsSparseButRoutine()
    {
        var resolver =
            new SystemBiologicalSurveyJudgementContextResolver();


        AutonomousJudgementContext context =
            resolver.Resolve(
                SurveyWithSignalCounts(
                    2),
                CommanderAvailability.Available);


        Assert.Equal(
            AutonomousAttentionReason.SparseBiologicalSignalCount,
            context.AttentionReason);

        Assert.Equal(
            AutonomousAttentionSignificance.Routine,
            context.Significance);
    }


    [Fact]
    public void Resolve_ThreeBiologicalSignals_BecomesInteresting()
    {
        var resolver =
            new SystemBiologicalSurveyJudgementContextResolver();


        AutonomousJudgementContext context =
            resolver.Resolve(
                SurveyWithSignalCounts(
                    3),
                CommanderAvailability.Available);


        Assert.Equal(
            AutonomousAttentionReason.InterestingBiologicalSignalCount,
            context.AttentionReason);

        Assert.Equal(
            AutonomousAttentionSignificance.Noteworthy,
            context.Significance);
    }


    [Fact]
    public void Resolve_FiveBiologicalSignals_RemainsInteresting()
    {
        var resolver =
            new SystemBiologicalSurveyJudgementContextResolver();


        AutonomousJudgementContext context =
            resolver.Resolve(
                SurveyWithSignalCounts(
                    5),
                CommanderAvailability.Available);


        Assert.Equal(
            AutonomousAttentionReason.InterestingBiologicalSignalCount,
            context.AttentionReason);

        Assert.Equal(
            AutonomousAttentionSignificance.Noteworthy,
            context.Significance);
    }


    [Fact]
    public void Resolve_SixBiologicalSignals_BecomesStrong()
    {
        var resolver =
            new SystemBiologicalSurveyJudgementContextResolver();


        AutonomousJudgementContext context =
            resolver.Resolve(
                SurveyWithSignalCounts(
                    6),
                CommanderAvailability.Available);


        Assert.Equal(
            AutonomousAttentionReason.StrongBiologicalSignalCount,
            context.AttentionReason);

        Assert.Equal(
            AutonomousAttentionSignificance.Noteworthy,
            context.Significance);
    }


    [Fact]
    public void Resolve_ElevenBiologicalSignals_RemainsStrong()
    {
        var resolver =
            new SystemBiologicalSurveyJudgementContextResolver();


        AutonomousJudgementContext context =
            resolver.Resolve(
                SurveyWithSignalCounts(
                    11),
                CommanderAvailability.Available);


        Assert.Equal(
            AutonomousAttentionReason.StrongBiologicalSignalCount,
            context.AttentionReason);

        Assert.Equal(
            AutonomousAttentionSignificance.Noteworthy,
            context.Significance);
    }


    [Fact]
    public void Resolve_TwelveBiologicalSignals_UsesExistingNoteworthyReason()
    {
        var resolver =
            new SystemBiologicalSurveyJudgementContextResolver();


        AutonomousJudgementContext context =
            resolver.Resolve(
                SurveyWithSignalCounts(
                    12),
                CommanderAvailability.Available);


        Assert.Equal(
            AutonomousAttentionReason.NoteworthyBiologicalSignalCount,
            context.AttentionReason);

        Assert.Equal(
            AutonomousAttentionSignificance.Noteworthy,
            context.Significance);
    }


    [Fact]
    public void Resolve_MultipleBodies_DoesNotSumSignalCounts()
    {
        var resolver =
            new SystemBiologicalSurveyJudgementContextResolver();


        AutonomousJudgementContext context =
            resolver.Resolve(
                SurveyWithSignalCounts(
                    2,
                    4),
                CommanderAvailability.Available);


        // 2 + 4 must NOT become a fictional six-signal body.
        //
        // The strongest individual body has four signals.

        Assert.Equal(
            AutonomousAttentionReason.InterestingBiologicalSignalCount,
            context.AttentionReason);

        Assert.Equal(
            AutonomousAttentionSignificance.Noteworthy,
            context.Significance);
    }


    [Fact]
    public void SparseCompletedSystem_WhenCommanderAvailable_ObservesSilently()
    {
        var resolver =
            new SystemBiologicalSurveyJudgementContextResolver();

        var engine =
            new JudgementEngine();


        AutonomousJudgementContext context =
            resolver.Resolve(
                SurveyWithSignalCounts(
                    2),
                CommanderAvailability.Available);


        JudgementResult result =
            engine.Evaluate(
                context);


        Assert.Equal(
            JudgementOutcome.Observe,
            result.Outcome);

        Assert.Equal(
            BehaviourMode.Observer,
            result.Behaviour);

        Assert.False(
            result.ShouldCommunicate);

        Assert.False(
            result.RequiresImmediateAttention);
    }


    [Fact]
    public void InterestingCompletedSystem_WhenCommanderAvailable_Communicates()
    {
        var resolver =
            new SystemBiologicalSurveyJudgementContextResolver();

        var engine =
            new JudgementEngine();


        AutonomousJudgementContext context =
            resolver.Resolve(
                SurveyWithSignalCounts(
                    3),
                CommanderAvailability.Available);


        JudgementResult result =
            engine.Evaluate(
                context);


        Assert.Equal(
            JudgementOutcome.Communicate,
            result.Outcome);

        Assert.Equal(
            BehaviourMode.Crewmate,
            result.Behaviour);

        Assert.True(
            result.ShouldCommunicate);

        Assert.False(
            result.RequiresImmediateAttention);
    }


    [Fact]
    public void StrongCompletedSystem_WhenCommanderAvailable_Communicates()
    {
        var resolver =
            new SystemBiologicalSurveyJudgementContextResolver();

        var engine =
            new JudgementEngine();


        AutonomousJudgementContext context =
            resolver.Resolve(
                SurveyWithSignalCounts(
                    6),
                CommanderAvailability.Available);


        JudgementResult result =
            engine.Evaluate(
                context);


        Assert.Equal(
            JudgementOutcome.Communicate,
            result.Outcome);

        Assert.True(
            result.ShouldCommunicate);

        Assert.False(
            result.RequiresImmediateAttention);
    }


    [Fact]
    public void NoteworthyCompletedSystem_WhenCommanderAvailable_Communicates()
    {
        var resolver =
            new SystemBiologicalSurveyJudgementContextResolver();

        var engine =
            new JudgementEngine();


        AutonomousJudgementContext context =
            resolver.Resolve(
                SurveyWithSignalCounts(
                    12),
                CommanderAvailability.Available);


        JudgementResult result =
            engine.Evaluate(
                context);


        Assert.Equal(
            JudgementOutcome.Communicate,
            result.Outcome);

        Assert.Equal(
            BehaviourMode.Crewmate,
            result.Behaviour);

        Assert.True(
            result.ShouldCommunicate);

        Assert.False(
            result.RequiresImmediateAttention);
    }


    [Fact]
    public void InterestingCompletedSystem_WhenCommanderLimited_Defers()
    {
        var resolver =
            new SystemBiologicalSurveyJudgementContextResolver();

        var engine =
            new JudgementEngine();


        AutonomousJudgementContext context =
            resolver.Resolve(
                SurveyWithSignalCounts(
                    3),
                CommanderAvailability.Limited);


        JudgementResult result =
            engine.Evaluate(
                context);


        Assert.Equal(
            JudgementOutcome.Defer,
            result.Outcome);

        Assert.Equal(
            BehaviourMode.Observer,
            result.Behaviour);

        Assert.False(
            result.ShouldCommunicate);

        Assert.False(
            result.RequiresImmediateAttention);
    }


    private static SystemBiologicalSurveyUnderstanding
        SurveyWithoutBiology()
    {
        return new SystemBiologicalSurveyUnderstanding(
            SystemAddress:
                123456789,
            SystemName:
                "ARGUS Test System",
            BodyCount:
                8,
            BiologicalBodies:
                Array.Empty<
                    SystemBiologicalBodyUnderstanding>());
    }


    private static SystemBiologicalSurveyUnderstanding
        SurveyWithSignalCounts(
            params int[] biologicalSignalCounts)
    {
        return new SystemBiologicalSurveyUnderstanding(
            SystemAddress:
                123456789,
            SystemName:
                "ARGUS Test System",
            BodyCount:
                8,
            BiologicalBodies:
                biologicalSignalCounts
                    .Select(
                        (count, index) =>
                            new SystemBiologicalBodyUnderstanding(
                                BodyKey:
                                    new BodyBiologyKey(
                                        123456789,
                                        index + 1),
                                BodyName:
                                    $"ARGUS Test System {index + 1}",
                                BiologicalSignalCount:
                                    count,
                                SurveyedGenuses:
                                    Array.Empty<
                                        SurveyedBiologicalGenus>()))
                    .ToArray());
    }
}