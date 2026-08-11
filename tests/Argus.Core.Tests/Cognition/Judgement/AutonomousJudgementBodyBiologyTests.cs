using Argus.Core;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;
using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Tests.Cognition;

// -----------------------------------------------------------------------------
// Operation COGNITION
//
// FM-028.
//
// Protects the arbitration boundary for timely body-level biological curiosity.
//
// Fresh FSS body Understanding must be able to enter the same autonomous
// Judgement path already used by completed-system biological Understanding.
//
// Existing primary attention remains authoritative.
// Fresh Understanding outranks older retained curiosity.
// -----------------------------------------------------------------------------

public sealed class AutonomousJudgementBodyBiologyTests
{
    [Fact]
    public void FreshInterestingBody_WithoutSystemCompletion_BecomesCurrentCandidate()
    {
        var resolver =
            new AutonomousJudgementContextResolver();


        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    AutonomousAttentionResolution.None,
                    new[]
                    {
                        BodyUpdate(
                            4)
                    },
                    Array.Empty<
                        SystemBiologicalSurveyUnderstanding>(),
                    CommanderAvailability.Available,
                    pendingBiologicalCuriosity:
                        null));


        Assert.Equal(
            AttentionTarget.Environment,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason
                .InterestingBiologicalSignalCount,
            result.AttentionReason);

        Assert.Equal(
            AutonomousAttentionSignificance.Noteworthy,
            result.Significance);
    }


    [Fact]
    public void ExistingSafetyAttention_WinsOverFreshInterestingBody()
    {
        var resolver =
            new AutonomousJudgementContextResolver();


        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    new AutonomousAttentionResolution(
                        Attention:
                            AttentionTarget.Safety,
                        Reason:
                            AutonomousAttentionReason.LowFuel),
                    new[]
                    {
                        BodyUpdate(
                            12)
                    },
                    Array.Empty<
                        SystemBiologicalSurveyUnderstanding>(),
                    CommanderAvailability.Available,
                    pendingBiologicalCuriosity:
                        null));


        Assert.Equal(
            AttentionTarget.Safety,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason.LowFuel,
            result.AttentionReason);
    }


    [Fact]
    public void FreshBodyUnderstanding_WinsOverOlderPendingCuriosity()
    {
        var resolver =
            new AutonomousJudgementContextResolver();


        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    AutonomousAttentionResolution.None,
                    new[]
                    {
                        BodyUpdate(
                            6)
                    },
                    Array.Empty<
                        SystemBiologicalSurveyUnderstanding>(),
                    CommanderAvailability.Available,
                    PendingInteresting()));


        Assert.Equal(
            AutonomousAttentionReason
                .StrongBiologicalSignalCount,
            result.AttentionReason);
    }


    private static BiologicalSurveyUpdateUnderstanding
        BodyUpdate(
            int biologicalSignalCount)
    {
        return new BiologicalSurveyUpdateUnderstanding(
            Kind:
                BiologicalSurveyUpdateKind
                    .BiologicalSignalsObserved,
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
                    SurveyedBiologicalGenus>());
    }


    private static AutonomousJudgementContext
        PendingInteresting()
    {
        return new AutonomousJudgementContext(
            Attention:
                AttentionTarget.Environment,
            AttentionReason:
                AutonomousAttentionReason
                    .InterestingBiologicalSignalCount,
            Availability:
                CommanderAvailability.Limited,
            Significance:
                AutonomousAttentionSignificance.Noteworthy);
    }
}
