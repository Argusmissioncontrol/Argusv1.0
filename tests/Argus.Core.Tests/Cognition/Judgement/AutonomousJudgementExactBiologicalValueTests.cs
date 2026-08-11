using Argus.Core;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;
using Argus.Core.Cognition.Understanding;
using Xunit;

namespace Argus.Core.Tests.Cognition;

public sealed class AutonomousJudgementExactBiologicalValueTests
{
    [Fact]
    public void ExistingSafetyAttention_WinsOverConfirmedHighValueSpecies()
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

                    ExactValue(
                        19_010_800),

                    Array.Empty<
                        BiologicalSurveyUpdateUnderstanding>(),

                    Array.Empty<
                        SystemBiologicalSurveyUnderstanding>(),

                    CommanderAvailability.Available));


        Assert.Equal(
            AttentionTarget.Safety,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason.LowFuel,
            result.AttentionReason);
    }


    [Fact]
    public void ConfirmedHighValueSpecies_WinsOverCompletedSystemBiology()
    {
        var resolver =
            new AutonomousJudgementContextResolver();


        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    AutonomousAttentionResolution.None,

                    ExactValue(
                        19_010_800),

                    Array.Empty<
                        BiologicalSurveyUpdateUnderstanding>(),

                    new[]
                    {
                        CompletedSystem(
                            12)
                    },

                    CommanderAvailability.Available));


        Assert.Equal(
            AutonomousAttentionReason
                .ConfirmedHighValueSpecies,
            result.AttentionReason);
    }


    [Fact]
    public void RoutineExactValue_DoesNotDisplaceCompletedSystemBiology()
    {
        var resolver =
            new AutonomousJudgementContextResolver();


        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    AutonomousAttentionResolution.None,

                    ExactValue(
                        7_252_500),

                    Array.Empty<
                        BiologicalSurveyUpdateUnderstanding>(),

                    new[]
                    {
                        CompletedSystem(
                            12)
                    },

                    CommanderAvailability.Available));


        Assert.Equal(
            AutonomousAttentionReason
                .NoteworthyBiologicalSignalCount,
            result.AttentionReason);
    }


    private static ConfirmedBiologicalSpeciesValueUnderstanding
        ExactValue(
            int baseValue)
    {
        return new ConfirmedBiologicalSpeciesValueUnderstanding(
            SpeciesId:
                "$Codex_Ent_Stratum_07_Name;",
            SpeciesName:
                "Stratum Tectonicas",
            CatalogueSpeciesName:
                "Stratum Tectonicas",
            CatalogueBaseValue:
                baseValue,
            ObservedAtUtc:
                DateTimeOffset.Parse(
                    "2026-08-11T22:00:00Z"));
    }


    private static SystemBiologicalSurveyUnderstanding
        CompletedSystem(
            int biologicalSignalCount)
    {
        const long systemAddress =
            123456789;


        return new SystemBiologicalSurveyUnderstanding(
            SystemAddress:
                systemAddress,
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
                                systemAddress,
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
