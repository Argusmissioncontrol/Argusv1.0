using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;
using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Tests.Cognition.Judgement;

public sealed class FssObjectiveJudgementTests
{
    [Fact]
    public void NotableStellarPhenomenon_OpenExploration_RemainsNoteworthy()
    {
        var resolver =
            new FssSignalJudgementContextResolver();


        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    Signal(
                        FssSignalKind.NotableStellarPhenomenon),
                    CommanderAvailability.Available,
                    new CommanderObjectiveContext(
                        CommanderObjective.OpenExploration)));


        Assert.Equal(
            AttentionTarget.Environment,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason.NotableStellarPhenomenonOpportunity,
            result.AttentionReason);

        Assert.Equal(
            AutonomousAttentionSignificance.Noteworthy,
            result.Significance);
    }


    [Fact]
    public void NotableStellarPhenomenon_BiologicalSearch_IsRestrained()
    {
        var resolver =
            new FssSignalJudgementContextResolver();


        AutonomousJudgementContext? result =
            resolver.Resolve(
                Signal(
                    FssSignalKind.NotableStellarPhenomenon),
                CommanderAvailability.Available,
                new CommanderObjectiveContext(
                    CommanderObjective.BiologicalSearch));


        Assert.Null(
            result);
    }


    [Fact]
    public void NonHumanSignal_BiologicalSearch_RemainsHazardRelevant()
    {
        var resolver =
            new FssSignalJudgementContextResolver();


        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    Signal(
                        FssSignalKind.NonHumanSignal),
                    CommanderAvailability.Available,
                    new CommanderObjectiveContext(
                        CommanderObjective.BiologicalSearch)));


        Assert.Equal(
            AutonomousAttentionReason.NonHumanSignalHazard,
            result.AttentionReason);

        Assert.Equal(
            AutonomousAttentionSignificance.Noteworthy,
            result.Significance);
    }


    [Fact]
    public void UnknownObjective_DoesNotInventConflict()
    {
        var resolver =
            new FssSignalJudgementContextResolver();


        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    Signal(
                        FssSignalKind.NotableStellarPhenomenon),
                    CommanderAvailability.Available,
                    CommanderObjectiveContext.Unknown));


        Assert.Equal(
            AutonomousAttentionReason.NotableStellarPhenomenonOpportunity,
            result.AttentionReason);
    }


    [Fact]
    public void Batch_NotableStellarPhenomenon_BiologicalSearch_IsRestrained()
    {
        var resolver =
            new FssSignalJudgementContextResolver();


        AutonomousJudgementContext? result =
            resolver.Resolve(
                new[]
                {
                    Signal(
                        FssSignalKind.NotableStellarPhenomenon)
                },
                CommanderAvailability.Available,
                new CommanderObjectiveContext(
                    CommanderObjective.BiologicalSearch));


        Assert.Null(
            result);
    }


    [Fact]
    public void Batch_RoutineAndNsp_BiologicalSearch_FallsBackToRoutine()
    {
        var resolver =
            new FssSignalJudgementContextResolver();


        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    new[]
                    {
                        Signal(
                            FssSignalKind.Station),

                        Signal(
                            FssSignalKind.NotableStellarPhenomenon)
                    },
                    CommanderAvailability.Available,
                    new CommanderObjectiveContext(
                        CommanderObjective.BiologicalSearch)));


        Assert.Equal(
            AutonomousAttentionSignificance.Routine,
            result.Significance);

        Assert.Equal(
            AutonomousAttentionReason.None,
            result.AttentionReason);
    }


    [Fact]
    public void Batch_NspAndNonHuman_BiologicalSearch_LeavesHazardRelevantSignal()
    {
        var resolver =
            new FssSignalJudgementContextResolver();


        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    new[]
                    {
                        Signal(
                            FssSignalKind.NotableStellarPhenomenon),

                        Signal(
                            FssSignalKind.NonHumanSignal)
                    },
                    CommanderAvailability.Available,
                    new CommanderObjectiveContext(
                        CommanderObjective.BiologicalSearch)));


        Assert.Equal(
            AutonomousAttentionReason.NonHumanSignalHazard,
            result.AttentionReason);

        Assert.Equal(
            AutonomousAttentionSignificance.Noteworthy,
            result.Significance);
    }


    private static FssSignalUnderstanding Signal(
        FssSignalKind kind)
    {
        FssSignalDomain domain =
            kind switch
            {
                FssSignalKind.NotableStellarPhenomenon =>
                    FssSignalDomain.Phenomenon,

                FssSignalKind.NonHumanSignal =>
                    FssSignalDomain.TransientUss,

                FssSignalKind.Station =>
                    FssSignalDomain.Infrastructure,

                _ =>
                    FssSignalDomain.Unknown
            };


        return new FssSignalUnderstanding(
            SystemAddress:
                123,
            Domain:
                domain,
            Kind:
                kind,
            SignalType:
                "test",
            SignalName:
                "test",
            SignalNameLocalised:
                null,
            UssType:
                null,
            UssTypeLocalised:
                null,
            ThreatLevel:
                null,
            TimeRemaining:
                null,
            SpawningFaction:
                null,
            SpawningFactionLocalised:
                null,
            SpawningState:
                null,
            SpawningStateLocalised:
                null,
            SpawningPower:
                null,
            OpposingPower:
                null,
            IsStation:
                null,
            ObservedAtUtc:
                DateTimeOffset.Parse(
                    "2026-08-14T00:00:00Z"));
    }
}
