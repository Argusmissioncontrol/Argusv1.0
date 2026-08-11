using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;
using Argus.Core.Cognition.Understanding;
using Xunit;

namespace Argus.Core.Tests.Cognition;

public sealed class ConfirmedBiologicalSpeciesValueJudgementContextResolverTests
{
    [Fact]
    public void UnknownCatalogueValue_DoesNotInventValueAttention()
    {
        var resolver =
            new ConfirmedBiologicalSpeciesValueJudgementContextResolver();


        Assert.Null(
            resolver.Resolve(
                Understanding(
                    null),
                CommanderAvailability.Available));
    }


    [Fact]
    public void RoutineKnownSpecies_DoesNotClaimAutonomousAttention()
    {
        var resolver =
            new ConfirmedBiologicalSpeciesValueJudgementContextResolver();


        Assert.Null(
            resolver.Resolve(
                Understanding(
                    7_252_500),
                CommanderAvailability.Available));
    }


    [Fact]
    public void TopQuartileSpecies_BecomesNoteworthyExactValueContext()
    {
        var resolver =
            new ConfirmedBiologicalSpeciesValueJudgementContextResolver();


        AutonomousJudgementContext context =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    Understanding(
                        7_774_700),
                    CommanderAvailability.Available));


        Assert.Equal(
            AttentionTarget.Environment,
            context.Attention);

        Assert.Equal(
            AutonomousAttentionReason
                .ConfirmedNoteworthyValueSpecies,
            context.AttentionReason);

        Assert.Equal(
            AutonomousAttentionSignificance.Noteworthy,
            context.Significance);
    }


    [Fact]
    public void TopDecileSpecies_BecomesHighExactValueContext()
    {
        var resolver =
            new ConfirmedBiologicalSpeciesValueJudgementContextResolver();


        AutonomousJudgementContext context =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    Understanding(
                        19_010_800),
                    CommanderAvailability.Available));


        Assert.Equal(
            AutonomousAttentionReason
                .ConfirmedHighValueSpecies,
            context.AttentionReason);

        Assert.Equal(
            AutonomousAttentionSignificance.Noteworthy,
            context.Significance);
    }


    [Fact]
    public void HighSpecies_WhenCommanderLimited_IsDeferredByExistingJudgement()
    {
        var resolver =
            new ConfirmedBiologicalSpeciesValueJudgementContextResolver();


        AutonomousJudgementContext context =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    Understanding(
                        19_010_800),
                    CommanderAvailability.Limited));


        JudgementResult judgement =
            new JudgementEngine()
                .Evaluate(
                    context);


        Assert.Equal(
            JudgementOutcome.Defer,
            judgement.Outcome);

        Assert.Equal(
            BehaviourMode.Observer,
            judgement.Behaviour);

        Assert.False(
            judgement.ShouldCommunicate);
    }


    private static ConfirmedBiologicalSpeciesValueUnderstanding
        Understanding(
            int? baseValue)
    {
        return new ConfirmedBiologicalSpeciesValueUnderstanding(
            SpeciesId:
                "$Codex_Ent_Test_Name;",
            SpeciesName:
                "ARGUS Test Species",
            CatalogueSpeciesName:
                baseValue.HasValue
                    ? "ARGUS Test Species"
                    : null,
            CatalogueBaseValue:
                baseValue,
            ObservedAtUtc:
                DateTimeOffset.Parse(
                    "2026-08-11T22:00:00Z"));
    }
}
