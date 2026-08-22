using System.Text.Json;
using Argus.Core;
using Argus.Core.Cognition.Communication;
using Argus.Core.Cognition.Judgement;
using Xunit;

namespace Argus.Core.Tests.Cognition.Judgement;

public sealed class BiologicalSweepOpportunityKnownValueUpsideTests
{
    [Fact]
    public void CandidateAssembler_PreservesHighestKnownEligibleValueWithoutBoundingPartialBody()
    {
        var biology =
            new BiologicalSurveyKnowledge();

        biology.Observe(
            new[]
            {
                Saa(
                    500,
                    5,
                    "Partial Value Body",
                    2)
            });


        var environment =
            new BodyEnvironmentKnowledge();

        environment.Observe(
            new[]
            {
                Scan(
                    500,
                    5,
                    "Partial Value Body")
            });


        BiologicalSweepOpportunityJudgementCandidate result =
            Assert.Single(
                new BiologicalSweepOpportunityJudgementCandidateResolver()
                    .Resolve(
                        new[]
                        {
                            new BodyBiologyKey(
                                500,
                                5)
                        },
                        biology,
                        environment));


        Assert.False(
            result.IsBodyValueRangeBounded);

        Assert.Null(
            result.MinimumCatalogueBaseValue);

        Assert.Null(
            result.MaximumCatalogueBaseValue);

        Assert.Equal(
            1_658_500,
            result.HighestKnownEligibleSpeciesCatalogueBaseValue);
    }


    [Fact]
    public void Judgement_HigherSignalLeaderRemainsLeaderWhileRicherKnownAlternativeIsAcknowledged()
    {
        BiologicalSweepOpportunityJudgementCandidate leader =
            Candidate(
                100,
                1,
                "Five Signals",
                5,
                1_600_000);

        BiologicalSweepOpportunityJudgementCandidate alternative =
            Candidate(
                200,
                2,
                "Four Signals Richer Possibility",
                4,
                3_500_000);


        BiologicalSweepOpportunityJudgement result =
            new BiologicalSweepOpportunityJudgementResolver()
                .Resolve(
                    new[]
                    {
                        alternative,
                        leader
                    });


        BiologicalSweepOpportunityJudgementCandidate resolvedLeader =
            Assert.Single(
                result.LeadingCandidates);


        Assert.Equal(
            leader.BodyKey,
            resolvedLeader.BodyKey);

        Assert.False(
            result.IsComplete);

        Assert.Equal(
            BiologicalSweepOpportunityJudgementBasis.SignalRichness,
            result.Basis);


        BiologicalSweepOpportunityJudgementCandidate acknowledgement =
            Assert.Single(
                result.KnownValueUpsideCandidates);


        Assert.Equal(
            alternative.BodyKey,
            acknowledgement.BodyKey);
    }


    [Fact]
    public void Judgement_UnknownLeaderValueDoesNotInventRelativeValueUpside()
    {
        BiologicalSweepOpportunityJudgement result =
            new BiologicalSweepOpportunityJudgementResolver()
                .Resolve(
                    new[]
                    {
                        Candidate(
                            100,
                            1,
                            "Five Signals Unknown Value",
                            5,
                            null),

                        Candidate(
                            200,
                            2,
                            "Four Signals Known Value",
                            4,
                            5_000_000)
                    });


        Assert.Equal(
            BiologicalSweepOpportunityJudgementBasis.SignalRichness,
            result.Basis);

        Assert.Empty(
            result.KnownValueUpsideCandidates);
    }


    [Fact]
    public void Judgement_KnownValueUpsideNeverChangesSignalDominance()
    {
        BiologicalSweepOpportunityJudgement result =
            new BiologicalSweepOpportunityJudgementResolver()
                .Resolve(
                    new[]
                    {
                        Candidate(
                            100,
                            1,
                            "Signal Leader",
                            6,
                            1_000_000),

                        Candidate(
                            200,
                            2,
                            "Extreme Known Possibility",
                            2,
                            100_000_000)
                    });


        BiologicalSweepOpportunityJudgementCandidate leader =
            Assert.Single(
                result.LeadingCandidates);


        Assert.Equal(
            new BodyBiologyKey(
                100,
                1),
            leader.BodyKey);

        Assert.Equal(
            BiologicalSweepOpportunityJudgementBasis.SignalRichness,
            result.Basis);

        Assert.Single(
            result.KnownValueUpsideCandidates);
    }


    [Fact]
    public void Expression_AcknowledgesRicherKnownPossibilityWithoutChangingWinner()
    {
        BiologicalSweepOpportunityJudgementCandidate leader =
            Candidate(
                100,
                1,
                "Signal Leader",
                5,
                1_600_000);

        BiologicalSweepOpportunityJudgementCandidate alternative =
            Candidate(
                200,
                2,
                "Value Prospect",
                4,
                3_500_000);


        var judgement =
            new BiologicalSweepOpportunityJudgement(
                IsAvailable:
                    true,

                IsComplete:
                    false,

                Basis:
                    BiologicalSweepOpportunityJudgementBasis.SignalRichness,

                LeadingCandidates:
                    new[]
                    {
                        leader
                    })
            {
                KnownValueUpsideCandidates =
                    new[]
                    {
                        alternative
                    }
            };


        string result =
            new BiologicalSweepBestHitExpression()
                .Express(
                    judgement);


        Assert.Equal(
            "Signal Leader looks like the strongest hit on the evidence I have with 5 known biological signals, but the value side of the comparison is still incomplete. Value Prospect does have a higher-value known species possibility than the leader among the catalogue matches I currently know, but that partial evidence does not overturn the comparison.",
            result);
    }


    private static BiologicalSweepOpportunityJudgementCandidate Candidate(
        long systemAddress,
        int bodyId,
        string bodyName,
        int signals,
        int? highestKnownEligibleValue)
    {
        return
            new BiologicalSweepOpportunityJudgementCandidate(
                BodyKey:
                    new BodyBiologyKey(
                        systemAddress,
                        bodyId),

                BodyName:
                    bodyName,

                BiologicalSignalCount:
                    signals,

                HasKnowledgeConflict:
                    false,

                IsBodyValueRangeBounded:
                    false,

                MinimumCatalogueBaseValue:
                    null,

                MaximumCatalogueBaseValue:
                    null)
            {
                HighestKnownEligibleSpeciesCatalogueBaseValue =
                    highestKnownEligibleValue
            };
    }


    private static string Saa(
        long systemAddress,
        int bodyId,
        string bodyName,
        int signalCount)
    {
        return JsonSerializer.Serialize(
            new
            {
                timestamp =
                    "2026-08-22T12:00:00Z",

                @event =
                    "SAASignalsFound",

                BodyName =
                    bodyName,

                BodyID =
                    bodyId,

                SystemAddress =
                    systemAddress,

                Signals =
                    new[]
                    {
                        new
                        {
                            Type =
                                "$SAA_SignalType_Biological;",

                            Count =
                                signalCount
                        }
                    },

                Genuses =
                    new[]
                    {
                        new
                        {
                            Genus =
                                "$Codex_Ent_Bacterial_Genus_Name;",

                            Genus_Localised =
                                "Bacterium"
                        }
                    }
            });
    }


    private static string Scan(
        long systemAddress,
        int bodyId,
        string bodyName)
    {
        return JsonSerializer.Serialize(
            new
            {
                timestamp =
                    "2026-08-22T12:00:01Z",

                @event =
                    "Scan",

                BodyName =
                    bodyName,

                BodyID =
                    bodyId,

                SystemAddress =
                    systemAddress,

                PlanetClass =
                    "Rocky body",

                Atmosphere =
                    "thin ammonia atmosphere",

                AtmosphereType =
                    "Ammonia",

                AtmosphereComposition =
                    new[]
                    {
                        new
                        {
                            Name =
                                "Ammonia",

                            Percent =
                                100.0
                        }
                    },

                Volcanism =
                    "",

                SurfaceTemperature =
                    166.831711,

                SurfaceGravity =
                    1.279993,

                SurfacePressure =
                    105.508911,

                Landable =
                    true,

                MassEM =
                    0.003897,

                Radius =
                    1101564.25
            });
    }
}