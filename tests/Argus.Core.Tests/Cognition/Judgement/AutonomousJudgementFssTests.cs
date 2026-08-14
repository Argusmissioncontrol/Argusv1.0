using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;
using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Tests.Cognition;

// -----------------------------------------------------------------------------
// FM-037 through FM-040.
//
// Protects FSS participation in the central autonomous arbitration seam.
//
// Established Safety / ShipCondition remains sovereign.
//
// Routine FSS Understanding may reach Judgement as Routine.
//
// One fresh noteworthy FSS meaning may claim Environment attention.
//
// Routine FSS traffic must not suppress a noteworthy FSS meaning.
//
// More than one simultaneously eligible noteworthy FSS meaning currently fails
// toward restraint rather than inventing an unsupported priority.
// -----------------------------------------------------------------------------

public sealed class AutonomousJudgementFssTests
{
    [Fact]
    public void ExistingSafetyAttention_WinsOverNotableStellarPhenomenon()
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
                        Signal(
                            FssSignalKind.NotableStellarPhenomenon)
                    },
                    CommanderAvailability.Available));


        Assert.Equal(
            AttentionTarget.Safety,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason.LowFuel,
            result.AttentionReason);
    }


    [Fact]
    public void ExistingShipConditionAttention_WinsOverNonHumanSignal()
    {
        var resolver =
            new AutonomousJudgementContextResolver();


        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    new AutonomousAttentionResolution(
                        Attention:
                            AttentionTarget.ShipCondition,
                        Reason:
                            AutonomousAttentionReason.OverHeatingStarted),
                    new[]
                    {
                        Signal(
                            FssSignalKind.NonHumanSignal)
                    },
                    CommanderAvailability.Available));


        Assert.Equal(
            AttentionTarget.ShipCondition,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason.OverHeatingStarted,
            result.AttentionReason);
    }


    [Fact]
    public void NoExistingAttention_NotableStellarPhenomenonClaimsEnvironment()
    {
        var resolver =
            new AutonomousJudgementContextResolver();


        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    AutonomousAttentionResolution.None,
                    new[]
                    {
                        Signal(
                            FssSignalKind.NotableStellarPhenomenon)
                    },
                    CommanderAvailability.Available));


        Assert.Equal(
            AttentionTarget.Environment,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason
                .NotableStellarPhenomenonOpportunity,
            result.AttentionReason);

        Assert.Equal(
            AutonomousAttentionSignificance.Noteworthy,
            result.Significance);
    }


    [Fact]
    public void NoExistingAttention_NonHumanSignalClaimsEnvironmentNotSafety()
    {
        var resolver =
            new AutonomousJudgementContextResolver();


        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    AutonomousAttentionResolution.None,
                    new[]
                    {
                        Signal(
                            FssSignalKind.NonHumanSignal)
                    },
                    CommanderAvailability.Available));


        Assert.Equal(
            AttentionTarget.Environment,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason
                .NonHumanSignalHazard,
            result.AttentionReason);

        Assert.NotEqual(
            AttentionTarget.Safety,
            result.Attention);
    }


    [Fact]
    public void RoutineFssOnly_ReachesRoutineEnvironmentContext()
    {
        var resolver =
            new AutonomousJudgementContextResolver();


        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    AutonomousAttentionResolution.None,
                    new[]
                    {
                        Signal(
                            FssSignalKind.Station)
                    },
                    CommanderAvailability.Available));


        Assert.Equal(
            AttentionTarget.Environment,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason.None,
            result.AttentionReason);

        Assert.Equal(
            AutonomousAttentionSignificance.Routine,
            result.Significance);
    }


    [Fact]
    public void NoteworthyFss_WinsOverRoutineFssInSameBatch()
    {
        var resolver =
            new AutonomousJudgementContextResolver();


        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    AutonomousAttentionResolution.None,
                    new[]
                    {
                        Signal(
                            FssSignalKind.Station),

                        Signal(
                            FssSignalKind.NotableStellarPhenomenon)
                    },
                    CommanderAvailability.Available));


        Assert.Equal(
            AutonomousAttentionReason
                .NotableStellarPhenomenonOpportunity,
            result.AttentionReason);

        Assert.Equal(
            AutonomousAttentionSignificance.Noteworthy,
            result.Significance);
    }


    [Fact]
    public void MultipleNoteworthyFssCandidates_FailTowardRestraint()
    {
        var resolver =
            new AutonomousJudgementContextResolver();


        AutonomousJudgementContext? result =
            resolver.Resolve(
                AutonomousAttentionResolution.None,
                new[]
                {
                    Signal(
                        FssSignalKind.NotableStellarPhenomenon),

                    Signal(
                        FssSignalKind.NonHumanSignal)
                },
                CommanderAvailability.Available);


        Assert.Null(
            result);
    }

    [Fact]
    public void RoutineFss_WhenCommanderAvailable_ObservesSilently()
    {
        AutonomousJudgementContext context =
            Assert.IsType<AutonomousJudgementContext>(
                new AutonomousJudgementContextResolver()
                    .Resolve(
                        AutonomousAttentionResolution.None,
                        new[]
                        {
                            Signal(
                                FssSignalKind.Station)
                        },
                        CommanderAvailability.Available));


        JudgementResult judgement =
            new JudgementEngine()
                .Evaluate(
                    context);


        Assert.Equal(
            JudgementOutcome.Observe,
            judgement.Outcome);

        Assert.Equal(
            BehaviourMode.Observer,
            judgement.Behaviour);

        Assert.False(
            judgement.ShouldCommunicate);

        Assert.False(
            judgement.RequiresImmediateAttention);
    }


    [Fact]
    public void NotableStellarPhenomenon_WhenCommanderAvailable_Communicates()
    {
        AutonomousJudgementContext context =
            Assert.IsType<AutonomousJudgementContext>(
                new AutonomousJudgementContextResolver()
                    .Resolve(
                        AutonomousAttentionResolution.None,
                        new[]
                        {
                            Signal(
                                FssSignalKind.NotableStellarPhenomenon)
                        },
                        CommanderAvailability.Available));


        JudgementResult judgement =
            new JudgementEngine()
                .Evaluate(
                    context);


        Assert.Equal(
            JudgementOutcome.Communicate,
            judgement.Outcome);

        Assert.Equal(
            BehaviourMode.Crewmate,
            judgement.Behaviour);

        Assert.True(
            judgement.ShouldCommunicate);

        Assert.False(
            judgement.RequiresImmediateAttention);
    }


    [Fact]
    public void NotableStellarPhenomenon_WhenCommanderLimited_Defers()
    {
        AutonomousJudgementContext context =
            Assert.IsType<AutonomousJudgementContext>(
                new AutonomousJudgementContextResolver()
                    .Resolve(
                        AutonomousAttentionResolution.None,
                        new[]
                        {
                            Signal(
                                FssSignalKind.NotableStellarPhenomenon)
                        },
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

        Assert.False(
            judgement.RequiresImmediateAttention);
    }


    [Fact]
    public void NonHumanSignal_WhenCommanderAvailable_CommunicatesWithoutEmergencyInterruption()
    {
        AutonomousJudgementContext context =
            Assert.IsType<AutonomousJudgementContext>(
                new AutonomousJudgementContextResolver()
                    .Resolve(
                        AutonomousAttentionResolution.None,
                        new[]
                        {
                            Signal(
                                FssSignalKind.NonHumanSignal)
                        },
                        CommanderAvailability.Available));


        JudgementResult judgement =
            new JudgementEngine()
                .Evaluate(
                    context);


        Assert.Equal(
            JudgementOutcome.Communicate,
            judgement.Outcome);

        Assert.Equal(
            BehaviourMode.Crewmate,
            judgement.Behaviour);

        Assert.True(
            judgement.ShouldCommunicate);

        Assert.False(
            judgement.RequiresImmediateAttention);
    }


    [Fact]
    public void ConfirmedHighValueSpecies_WinsOverNotableStellarPhenomenon()
    {
        var resolver =
            new AutonomousJudgementContextResolver();


        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    establishedAttention:
                        AutonomousAttentionResolution.None,
                    confirmedSpeciesValue:
                        ExactHighValueSpecies(),
                    biologicalSurveyUpdates:
                        Array.Empty<
                            BiologicalSurveyUpdateUnderstanding>(),
                    systemBiologicalSurveyUpdates:
                        Array.Empty<
                            SystemBiologicalSurveyUnderstanding>(),
                    fssSignalUpdates:
                        new[]
                        {
                            Signal(
                                FssSignalKind.NotableStellarPhenomenon)
                        },
                    dssEfficiencyUpdates:
                        Array.Empty<
                            DssEfficiencyStreakContext>(),
                    availability:
                        CommanderAvailability.Available,
                    pendingBiologicalCuriosity:
                        null));


        Assert.Equal(
            AutonomousAttentionReason
                .ConfirmedHighValueSpecies,
            result.AttentionReason);
    }


    [Fact]
    public void NotableStellarPhenomenon_WinsOverDssStreak()
    {
        var resolver =
            new AutonomousJudgementContextResolver();


        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    establishedAttention:
                        AutonomousAttentionResolution.None,
                    confirmedSpeciesValue:
                        null,
                    biologicalSurveyUpdates:
                        Array.Empty<
                            BiologicalSurveyUpdateUnderstanding>(),
                    systemBiologicalSurveyUpdates:
                        Array.Empty<
                            SystemBiologicalSurveyUnderstanding>(),
                    fssSignalUpdates:
                        new[]
                        {
                            Signal(
                                FssSignalKind.NotableStellarPhenomenon)
                        },
                    dssEfficiencyUpdates:
                        new[]
                        {
                            EstablishedDssStreak()
                        },
                    availability:
                        CommanderAvailability.Available,
                    pendingBiologicalCuriosity:
                        null));


        Assert.Equal(
            AutonomousAttentionReason
                .NotableStellarPhenomenonOpportunity,
            result.AttentionReason);
    }


    [Fact]
    public void NotableStellarPhenomenon_WinsOverPendingBiologicalCuriosity()
    {
        var resolver =
            new AutonomousJudgementContextResolver();


        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    establishedAttention:
                        AutonomousAttentionResolution.None,
                    confirmedSpeciesValue:
                        null,
                    biologicalSurveyUpdates:
                        Array.Empty<
                            BiologicalSurveyUpdateUnderstanding>(),
                    systemBiologicalSurveyUpdates:
                        Array.Empty<
                            SystemBiologicalSurveyUnderstanding>(),
                    fssSignalUpdates:
                        new[]
                        {
                            Signal(
                                FssSignalKind.NotableStellarPhenomenon)
                        },
                    dssEfficiencyUpdates:
                        Array.Empty<
                            DssEfficiencyStreakContext>(),
                    availability:
                        CommanderAvailability.Available,
                    pendingBiologicalCuriosity:
                        PendingBiologicalCuriosity()));


        Assert.Equal(
            AutonomousAttentionReason
                .NotableStellarPhenomenonOpportunity,
            result.AttentionReason);
    }


    [Fact]
    public void RoutineFss_DoesNotDisplaceDssStreak()
    {
        var resolver =
            new AutonomousJudgementContextResolver();


        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    establishedAttention:
                        AutonomousAttentionResolution.None,
                    confirmedSpeciesValue:
                        null,
                    biologicalSurveyUpdates:
                        Array.Empty<
                            BiologicalSurveyUpdateUnderstanding>(),
                    systemBiologicalSurveyUpdates:
                        Array.Empty<
                            SystemBiologicalSurveyUnderstanding>(),
                    fssSignalUpdates:
                        new[]
                        {
                            Signal(
                                FssSignalKind.Station)
                        },
                    dssEfficiencyUpdates:
                        new[]
                        {
                            EstablishedDssStreak()
                        },
                    availability:
                        CommanderAvailability.Available,
                    pendingBiologicalCuriosity:
                        null));


        Assert.Equal(
            AutonomousAttentionReason
                .DssEfficiencyStreakEstablished,
            result.AttentionReason);
    }


    [Fact]
    public void RoutineFss_DoesNotDisplacePendingBiologicalCuriosity()
    {
        var resolver =
            new AutonomousJudgementContextResolver();


        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    establishedAttention:
                        AutonomousAttentionResolution.None,
                    confirmedSpeciesValue:
                        null,
                    biologicalSurveyUpdates:
                        Array.Empty<
                            BiologicalSurveyUpdateUnderstanding>(),
                    systemBiologicalSurveyUpdates:
                        Array.Empty<
                            SystemBiologicalSurveyUnderstanding>(),
                    fssSignalUpdates:
                        new[]
                        {
                            Signal(
                                FssSignalKind.Station)
                        },
                    dssEfficiencyUpdates:
                        Array.Empty<
                            DssEfficiencyStreakContext>(),
                    availability:
                        CommanderAvailability.Available,
                    pendingBiologicalCuriosity:
                        PendingBiologicalCuriosity()));


        Assert.Equal(
            AutonomousAttentionReason
                .InterestingBiologicalSignalCount,
            result.AttentionReason);
    }


    private static ConfirmedBiologicalSpeciesValueUnderstanding
        ExactHighValueSpecies()
    {
        return new ConfirmedBiologicalSpeciesValueUnderstanding(
            SpeciesId:
                "$Codex_Ent_Stratum_07_Name;",
            SpeciesName:
                "Stratum Tectonicas",
            CatalogueSpeciesName:
                "Stratum Tectonicas",
            CatalogueBaseValue:
                19_010_800,
            ObservedAtUtc:
                DateTimeOffset.Parse(
                    "2026-08-14T00:00:00Z"));
    }


    private static DssEfficiencyStreakContext
        EstablishedDssStreak()
    {
        return new DssEfficiencyStreakContext(
            Meaning:
                DssEfficiencyStreakMeaning.StreakEstablished,
            ConsecutiveAchievements:
                3,
            PreviousStreakLength:
                null);
    }


    private static AutonomousJudgementContext
        PendingBiologicalCuriosity()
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
                123456789,
            Domain:
                domain,
            Kind:
                kind,
            SignalType:
                null,
            SignalName:
                null,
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
