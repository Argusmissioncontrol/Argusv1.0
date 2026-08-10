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
// These tests protect the boundary established by FM-021 and FM-022:
//
// - ordinary biological information may be understood without being spoken;
// - exceptional biological richness may become noteworthy;
// - noteworthy curiosity still respects Commander availability;
// - biological richness alone does not grant strategic authority.
// -----------------------------------------------------------------------------

public sealed class SystemBiologicalSurveyJudgementContextResolverTests
{
    [Fact]
    public void Resolve_NoKnownBiologicalBodies_IsRoutineEnvironmentAttention()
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
    public void Resolve_ElevenBiologicalSignals_RemainsRoutine()
    {
        var resolver =
            new SystemBiologicalSurveyJudgementContextResolver();


        AutonomousJudgementContext context =
            resolver.Resolve(
                SurveyWithSignalCount(
                    11),
                CommanderAvailability.Available);


        Assert.Equal(
            AutonomousAttentionSignificance.Routine,
            context.Significance);
    }


    [Fact]
    public void Resolve_TwelveBiologicalSignals_BecomesNoteworthy()
    {
        var resolver =
            new SystemBiologicalSurveyJudgementContextResolver();


        AutonomousJudgementContext context =
            resolver.Resolve(
                SurveyWithSignalCount(
                    12),
                CommanderAvailability.Available);


        Assert.Equal(
            AttentionTarget.Environment,
            context.Attention);

        Assert.Equal(
            AutonomousAttentionReason.SystemSurveyCompleted,
            context.AttentionReason);

        Assert.Equal(
            AutonomousAttentionSignificance.Noteworthy,
            context.Significance);
    }


    [Fact]
    public void RoutineCompletedSystem_WhenCommanderAvailable_ObservesSilently()
    {
        var resolver =
            new SystemBiologicalSurveyJudgementContextResolver();

        var engine =
            new JudgementEngine();


        AutonomousJudgementContext context =
            resolver.Resolve(
                SurveyWithSignalCount(
                    11),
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
    public void NoteworthyCompletedSystem_WhenCommanderAvailable_Communicates()
    {
        var resolver =
            new SystemBiologicalSurveyJudgementContextResolver();

        var engine =
            new JudgementEngine();


        AutonomousJudgementContext context =
            resolver.Resolve(
                SurveyWithSignalCount(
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
    public void NoteworthyCompletedSystem_WhenCommanderLimited_Defers()
    {
        var resolver =
            new SystemBiologicalSurveyJudgementContextResolver();

        var engine =
            new JudgementEngine();


        AutonomousJudgementContext context =
            resolver.Resolve(
                SurveyWithSignalCount(
                    12),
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
        SurveyWithSignalCount(
            int biologicalSignalCount)
    {
        return new SystemBiologicalSurveyUnderstanding(
            SystemAddress:
                123456789,
            SystemName:
                "ARGUS Test System",
            BodyCount:
                8,
            BiologicalBodies:
                new[]
                {
                    new SystemBiologicalBodyUnderstanding(
                        BodyKey:
                            new BodyBiologyKey(
                                123456789,
                                4),
                        BodyName:
                            "ARGUS Test System 4",
                        BiologicalSignalCount:
                            biologicalSignalCount,
                        SurveyedGenuses:
                            Array.Empty<
                                SurveyedBiologicalGenus>())
                });
    }
}