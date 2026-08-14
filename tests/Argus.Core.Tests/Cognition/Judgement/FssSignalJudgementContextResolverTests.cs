using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;
using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Tests.Cognition;

// -----------------------------------------------------------------------------
// FM-037 through FM-039.
//
// Protects the first bounded FSS behavioural-significance seam.
//
// FM-036 has already established what the signal means.
//
// This resolver must:
//
// - keep routine recognised FSS traffic silent;
// - preserve Unknown as no autonomous behavioural claim;
// - recognise a Notable Stellar Phenomenon as noteworthy exploration meaning;
// - recognise a Nonhuman Signal as hazard-relevant without claiming immediate
//   combat or Safety attention.
//
// Final communication behaviour remains owned by JudgementEngine.
// -----------------------------------------------------------------------------

public sealed class FssSignalJudgementContextResolverTests
{
    [Theory]
    [InlineData(FssSignalKind.FleetCarrier)]
    [InlineData(FssSignalKind.Station)]
    [InlineData(FssSignalKind.Outpost)]
    [InlineData(FssSignalKind.Installation)]
    [InlineData(FssSignalKind.Megaship)]
    [InlineData(FssSignalKind.NavBeacon)]
    [InlineData(FssSignalKind.ResourceExtractionSite)]
    [InlineData(FssSignalKind.ConflictZone)]
    [InlineData(FssSignalKind.DegradedEmissions)]
    [InlineData(FssSignalKind.EncodedEmissions)]
    [InlineData(FssSignalKind.HighGradeEmissions)]
    [InlineData(FssSignalKind.ConvoyDispersal)]
    [InlineData(FssSignalKind.CeremonialComms)]
    [InlineData(FssSignalKind.PowerWreckage)]
    [InlineData(FssSignalKind.PowerConvoy)]
    [InlineData(FssSignalKind.PowerWeaponsFire)]
    [InlineData(FssSignalKind.PowerConvoyDistress)]
    public void RoutineRecognisedSignal_BecomesRoutineEnvironmentContext(
        FssSignalKind kind)
    {
        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                new FssSignalJudgementContextResolver()
                    .Resolve(
                        Understanding(
                            kind),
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
    public void UnknownSignal_DoesNotCreateAutonomousJudgementContext()
    {
        AutonomousJudgementContext? result =
            new FssSignalJudgementContextResolver()
                .Resolve(
                    Understanding(
                        FssSignalKind.Unknown),
                    CommanderAvailability.Available);


        Assert.Null(
            result);
    }


    [Fact]
    public void NotableStellarPhenomenon_BecomesNoteworthyEnvironmentContext()
    {
        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                new FssSignalJudgementContextResolver()
                    .Resolve(
                        Understanding(
                            FssSignalKind.NotableStellarPhenomenon),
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
    public void NonHumanSignal_BecomesNoteworthyEnvironmentContextNotSafety()
    {
        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                new FssSignalJudgementContextResolver()
                    .Resolve(
                        Understanding(
                            FssSignalKind.NonHumanSignal),
                        CommanderAvailability.Available));


        Assert.Equal(
            AttentionTarget.Environment,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason
                .NonHumanSignalHazard,
            result.AttentionReason);

        Assert.Equal(
            AutonomousAttentionSignificance.Noteworthy,
            result.Significance);

        Assert.NotEqual(
            AttentionTarget.Safety,
            result.Attention);
    }


    private static FssSignalUnderstanding Understanding(
        FssSignalKind kind)
    {
        FssSignalDomain domain =
            kind switch
            {
                FssSignalKind.NotableStellarPhenomenon =>
                    FssSignalDomain.Phenomenon,

                FssSignalKind.NonHumanSignal =>
                    FssSignalDomain.TransientUss,

                FssSignalKind.FleetCarrier or
                FssSignalKind.Station or
                FssSignalKind.Outpost or
                FssSignalKind.Installation or
                FssSignalKind.Megaship or
                FssSignalKind.NavBeacon =>
                    FssSignalDomain.Infrastructure,

                FssSignalKind.ResourceExtractionSite or
                FssSignalKind.ConflictZone =>
                    FssSignalDomain.ActivitySite,

                _ =>
                    FssSignalDomain.TransientUss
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