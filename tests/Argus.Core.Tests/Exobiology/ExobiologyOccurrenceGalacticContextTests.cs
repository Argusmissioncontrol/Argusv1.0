using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

public sealed class ExobiologyOccurrenceGalacticContextTests
{
    [Fact]
    public void RegionUnrestrictedCondition_RemainsEligibleWithoutRegionKnowledge()
    {
        var condition =
            new ExobiologyOccurrenceConditionSet();


        ExobiologyOccurrenceConditionEvaluation result =
            ExobiologyOccurrenceConditionEvaluator.Evaluate(
                Context(
                    region:
                        null),
                condition);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void KnownAllowedRegion_SatisfiesRegionCondition()
    {
        var condition =
            RegionCondition(
                18);


        ExobiologyOccurrenceConditionEvaluation result =
            ExobiologyOccurrenceConditionEvaluator.Evaluate(
                Context(
                    new GalacticRegion(
                        SystemAddress:
                            PlanetSystemAddress,
                        RegionId:
                            18,
                        RegionName:
                            "Allowed Test Region")),
                condition);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void MissingRegionKnowledge_RemainsIndeterminateWithExplicitMissingFact()
    {
        var condition =
            RegionCondition(
                18);


        ExobiologyOccurrenceConditionEvaluation result =
            ExobiologyOccurrenceConditionEvaluator.Evaluate(
                Context(
                    region:
                        null),
                condition);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            result.Status);

        Assert.Equal(
            new[]
            {
                "GalacticRegion"
            },
            result.MissingFacts);
    }


    [Fact]
    public void KnownWrongRegion_UnderPartialCoverageIsUnsupportedButNotDisproven()
    {
        var condition =
            RegionCondition(
                18);


        ExobiologyOccurrenceConditionEvaluation result =
            ExobiologyOccurrenceConditionEvaluator.EvaluateAny(
                Context(
                    new GalacticRegion(
                        SystemAddress:
                            PlanetSystemAddress,
                        RegionId:
                            7,
                        RegionName:
                            "Wrong Test Region")),
                new[]
                {
                    condition
                },
                ExobiologyOccurrenceCoverage.Partial);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void KnownWrongRegion_UnderCompleteCoverageCanBeIneligible()
    {
        var condition =
            RegionCondition(
                18);


        ExobiologyOccurrenceConditionEvaluation result =
            ExobiologyOccurrenceConditionEvaluator.EvaluateAny(
                Context(
                    new GalacticRegion(
                        SystemAddress:
                            PlanetSystemAddress,
                        RegionId:
                            7,
                        RegionName:
                            "Wrong Test Region")),
                new[]
                {
                    condition
                },
                ExobiologyOccurrenceCoverage.Complete);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Ineligible,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void RegionFromDifferentSystem_IsNeverUsedAsBodyEvidence()
    {
        var condition =
            RegionCondition(
                18);


        ExobiologyOccurrenceConditionEvaluation result =
            ExobiologyOccurrenceConditionEvaluator.Evaluate(
                Context(
                    new GalacticRegion(
                        SystemAddress:
                            999999999,
                        RegionId:
                            18,
                        RegionName:
                            "Right Region Wrong System")),
                condition);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            result.Status);

        Assert.Equal(
            new[]
            {
                "GalacticRegion"
            },
            result.MissingFacts);
    }


    [Fact]
    public void KnownExcludedRegion_FailsExcludedRegionCondition()
    {
        var condition =
            ExcludedRegionCondition(
                18);


        ExobiologyOccurrenceConditionEvaluation result =
            ExobiologyOccurrenceConditionEvaluator.Evaluate(
                Context(
                    new GalacticRegion(
                        SystemAddress:
                            PlanetSystemAddress,
                        RegionId:
                            18,
                        RegionName:
                            "Excluded Test Region")),
                condition);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Ineligible,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void KnownDifferentRegion_SatisfiesExcludedRegionCondition()
    {
        var condition =
            ExcludedRegionCondition(
                18);


        ExobiologyOccurrenceConditionEvaluation result =
            ExobiologyOccurrenceConditionEvaluator.Evaluate(
                Context(
                    new GalacticRegion(
                        SystemAddress:
                            PlanetSystemAddress,
                        RegionId:
                            7,
                        RegionName:
                            "Different Test Region")),
                condition);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void MissingRegionKnowledge_ExcludedConditionRemainsIndeterminate()
    {
        var condition =
            ExcludedRegionCondition(
                18);


        ExobiologyOccurrenceConditionEvaluation result =
            ExobiologyOccurrenceConditionEvaluator.Evaluate(
                Context(
                    region:
                        null),
                condition);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            result.Status);

        Assert.Equal(
            new[]
            {
                "GalacticRegion"
            },
            result.MissingFacts);
    }


    [Fact]
    public void ExcludedRegion_UnderPartialCoverageIsUnsupportedButNotDisproven()
    {
        var condition =
            ExcludedRegionCondition(
                18);


        ExobiologyOccurrenceConditionEvaluation result =
            ExobiologyOccurrenceConditionEvaluator.EvaluateAny(
                Context(
                    new GalacticRegion(
                        SystemAddress:
                            PlanetSystemAddress,
                        RegionId:
                            18,
                        RegionName:
                            "Excluded Test Region")),
                new[]
                {
                    condition
                },
                ExobiologyOccurrenceCoverage.Partial);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void ExcludedRegionFromDifferentSystem_IsNeverUsedAsBodyEvidence()
    {
        var condition =
            ExcludedRegionCondition(
                18);


        ExobiologyOccurrenceConditionEvaluation result =
            ExobiologyOccurrenceConditionEvaluator.Evaluate(
                Context(
                    new GalacticRegion(
                        SystemAddress:
                            999999999,
                        RegionId:
                            18,
                        RegionName:
                            "Excluded Region Wrong System")),
                condition);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            result.Status);

        Assert.Equal(
            new[]
            {
                "GalacticRegion"
            },
            result.MissingFacts);
    }

    private const long PlanetSystemAddress =
        84256101090;


    private static ExobiologyOccurrenceConditionSet RegionCondition(
        params int[] regionIds)
    {
        return new ExobiologyOccurrenceConditionSet
        {
            GalacticRegionIds =
                regionIds
        };
    }


    private static ExobiologyOccurrenceConditionSet ExcludedRegionCondition(
        params int[] regionIds)
    {
        return new ExobiologyOccurrenceConditionSet
        {
            ExcludedGalacticRegionIds =
                regionIds
        };
    }

    private static ExobiologyOccurrenceContext Context(
        GalacticRegion? region)
    {
        return new ExobiologyOccurrenceContext(
            Body:
                PlanetA(),
            GalacticRegion:
                region);
    }


    private static BodyEnvironmentFacts PlanetA()
    {
        return new BodyEnvironmentFacts(
            Key:
                new BodyEnvironmentKey(
                    PlanetSystemAddress,
                    28),
            BodyName:
                "Wregoe LY-H c26-0 4 c",
            PlanetClass:
                "Rocky body",
            Atmosphere:
                "thin ammonia atmosphere",
            AtmosphereType:
                "Ammonia",
            AtmosphereComposition:
                new[]
                {
                    new AtmosphericConstituent(
                        "Ammonia",
                        100.0)
                },
            Volcanism:
                string.Empty,
            SurfaceTemperature:
                166.831711,
            SurfaceGravity:
                1.279993,
            SurfacePressure:
                105.508911,
            Landable:
                true,
            MassEM:
                0.003897,
            Radius:
                1101564.25,
            LatestObservedAtUtc:
                DateTimeOffset.Parse(
                    "2026-08-11T20:00:00Z"));
    }
}
