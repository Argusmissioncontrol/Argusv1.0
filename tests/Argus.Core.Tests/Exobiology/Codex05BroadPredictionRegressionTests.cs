using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

public sealed class Codex05BroadPredictionRegressionTests
{
    private const long TestSystemAddress =
        990000005006;

    private const double StandardGravityMetersPerSecondSquared =
        9.80665;


    [Fact]
    public void VariedEnvironment_AllRepresentedDimensionsMatch_IsEligible()
    {
        ExobiologyOccurrenceConditionEvaluation result =
            EvaluateComplete(
                Body(),
                Region(
                    TestSystemAddress,
                    18,
                    "Inner Orion Spur"),
                BroadCondition());


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void VariedEnvironment_WrongBodyClass_IsIneligibleUnderCompleteCoverage()
    {
        ExobiologyOccurrenceConditionEvaluation result =
            EvaluateComplete(
                Body() with
                {
                    PlanetClass =
                        "Icy body"
                },
                StandardRegion(),
                BroadCondition());


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Ineligible,
            result.Status);
    }


    [Fact]
    public void VariedEnvironment_ExcludedAtmosphere_IsIneligible()
    {
        ExobiologyOccurrenceConditionSet condition =
            BroadCondition() with
            {
                AtmosphereTypes =
                    Array.Empty<string>()
            };


        ExobiologyOccurrenceConditionEvaluation result =
            EvaluateComplete(
                Body() with
                {
                    AtmosphereType =
                        "Helium",

                    AtmosphereComposition =
                        new[]
                        {
                            new AtmosphericConstituent(
                                "Helium",
                                100.0)
                        }
                },
                StandardRegion(),
                condition);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Ineligible,
            result.Status);
    }


    [Fact]
    public void VariedEnvironment_ColdTemperatureBoundary_IsIneligible()
    {
        ExobiologyOccurrenceConditionEvaluation result =
            EvaluateComplete(
                Body() with
                {
                    SurfaceTemperature =
                        149.999
                },
                StandardRegion(),
                BroadCondition());


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Ineligible,
            result.Status);
    }


    [Fact]
    public void VariedEnvironment_HighGravityBoundary_IsIneligible()
    {
        ExobiologyOccurrenceConditionEvaluation result =
            EvaluateComplete(
                Body() with
                {
                    SurfaceGravity =
                        0.270001 *
                        StandardGravityMetersPerSecondSquared
                },
                StandardRegion(),
                BroadCondition());


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Ineligible,
            result.Status);
    }


    [Fact]
    public void VariedEnvironment_MissingPressure_RemainsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceConditionEvaluation result =
            EvaluateComplete(
                Body() with
                {
                    SurfacePressure =
                        null
                },
                StandardRegion(),
                BroadCondition());


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            result.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.SurfacePressure),
            result.MissingFacts);
    }


    [Fact]
    public void VariedEnvironment_WrongVolcanism_IsIneligible()
    {
        ExobiologyOccurrenceConditionEvaluation result =
            EvaluateComplete(
                Body() with
                {
                    Volcanism =
                        "Minor Iron Magma"
                },
                StandardRegion(),
                BroadCondition());


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Ineligible,
            result.Status);
    }


    [Fact]
    public void VariedEnvironment_CompositionBelowThreshold_IsIneligible()
    {
        ExobiologyOccurrenceConditionEvaluation result =
            EvaluateComplete(
                Body() with
                {
                    AtmosphereComposition =
                        new[]
                        {
                            new AtmosphericConstituent(
                                "CarbonDioxide",
                                95.01),

                            new AtmosphericConstituent(
                                "SulphurDioxide",
                                4.99)
                        }
                },
                StandardRegion(),
                BroadCondition());


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Ineligible,
            result.Status);
    }


    [Fact]
    public void VariedEnvironment_MissingComposition_RemainsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceConditionEvaluation result =
            EvaluateComplete(
                Body() with
                {
                    AtmosphereComposition =
                        null
                },
                StandardRegion(),
                BroadCondition());


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            result.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.AtmosphereComposition),
            result.MissingFacts);
    }


    [Fact]
    public void VariedEnvironment_WrongPositiveRegion_IsIneligible()
    {
        ExobiologyOccurrenceConditionEvaluation result =
            EvaluateComplete(
                Body(),
                Region(
                    TestSystemAddress,
                    30,
                    "Perseus Arm"),
                BroadCondition());


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Ineligible,
            result.Status);
    }


    [Fact]
    public void VariedEnvironment_ExplicitExcludedRegion_IsIneligible()
    {
        ExobiologyOccurrenceConditionSet condition =
            BroadCondition() with
            {
                GalacticRegionIds =
                    Array.Empty<int>(),

                ExcludedGalacticRegionIds =
                    new[]
                    {
                        1
                    }
            };


        ExobiologyOccurrenceConditionEvaluation result =
            EvaluateComplete(
                Body(),
                Region(
                    TestSystemAddress,
                    1,
                    "Galactic Centre"),
                condition);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Ineligible,
            result.Status);
    }


    [Fact]
    public void VariedEnvironment_WrongExactSystem_IsIneligible()
    {
        ExobiologyOccurrenceConditionEvaluation result =
            EvaluateComplete(
                Body() with
                {
                    Key =
                        new BodyEnvironmentKey(
                            TestSystemAddress + 1,
                            7)
                },
                Region(
                    TestSystemAddress + 1,
                    18,
                    "Inner Orion Spur"),
                BroadCondition());


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Ineligible,
            result.Status);
    }


    [Fact]
    public void VariedEnvironment_MismatchedRegionIdentity_IsMissingKnowledgeNotBiologicalFailure()
    {
        ExobiologyOccurrenceConditionEvaluation result =
            EvaluateComplete(
                Body(),
                Region(
                    TestSystemAddress + 1,
                    18,
                    "Inner Orion Spur"),
                BroadCondition());


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            result.Status);

        Assert.Contains(
            nameof(
                ExobiologyOccurrenceContext.GalacticRegion),
            result.MissingFacts);
    }


    [Fact]
    public void VariedEnvironment_KnownMismatchUnderPartialCoverage_RemainsIndeterminate()
    {
        var context =
            new ExobiologyOccurrenceContext(
                Body:
                    Body() with
                    {
                        PlanetClass =
                            "Icy body"
                    },
                GalacticRegion:
                    StandardRegion());


        ExobiologyOccurrenceConditionEvaluation result =
            ExobiologyOccurrenceConditionEvaluator.EvaluateAny(
                context,
                new[]
                {
                    BroadCondition()
                },
                ExobiologyOccurrenceCoverage.Partial);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void CurrentProductionCatalogue_PartialKnowledgeNeverTurnsKnownMismatchIntoImpossible()
    {
        IReadOnlyList<ExobiologyOccurrenceMatch> matches =
            ExobiologyOccurrenceCatalogue.Evaluate(
                new ExobiologyOccurrenceContext(
                    Body:
                        Body(),
                    GalacticRegion:
                        StandardRegion()));


        Assert.NotEmpty(
            matches);

        Assert.Contains(
            matches,
            match =>
                match.Status ==
                    ExobiologyOccurrenceMatchStatus.Eligible);

        Assert.Contains(
            matches,
            match =>
                match.Status ==
                    ExobiologyOccurrenceMatchStatus.Indeterminate);

        Assert.DoesNotContain(
            matches,
            match =>
                match.Status ==
                    ExobiologyOccurrenceMatchStatus.Ineligible);

        Assert.All(
            matches,
            match =>
                Assert.Equal(
                    ExobiologyOccurrenceCoverage.Partial,
                    match.Rule.Coverage));
    }


    private static ExobiologyOccurrenceConditionEvaluation EvaluateComplete(
        BodyEnvironmentFacts body,
        GalacticRegion region,
        ExobiologyOccurrenceConditionSet condition)
    {
        return ExobiologyOccurrenceConditionEvaluator.EvaluateAny(
            new ExobiologyOccurrenceContext(
                Body:
                    body,
                GalacticRegion:
                    region),
            new[]
            {
                condition
            },
            ExobiologyOccurrenceCoverage.Complete);
    }


    private static ExobiologyOccurrenceConditionSet BroadCondition()
    {
        return new ExobiologyOccurrenceConditionSet
        {
            AtmosphereTypes =
                new[]
                {
                    "CarbonDioxide"
                },

            ExcludedAtmosphereTypes =
                new[]
                {
                    "Helium"
                },

            PlanetClasses =
                new[]
                {
                    "Rocky body",
                    "High metal content body"
                },

            GalacticRegionIds =
                new[]
                {
                    18
                },

            ExcludedGalacticRegionIds =
                new[]
                {
                    1
                },

            RequiredSystemAddress =
                TestSystemAddress,

            SurfaceTemperatureK =
                new ExobiologyNumericConstraint(
                    Minimum:
                        150.0,
                    MinimumInclusive:
                        true,
                    Maximum:
                        200.0,
                    MaximumInclusive:
                        true),

            SurfaceGravityG =
                new ExobiologyNumericConstraint(
                    Maximum:
                        0.27,
                    MaximumInclusive:
                        true),

            SurfacePressurePa =
                new ExobiologyNumericConstraint(
                    Minimum:
                        100.0,
                    MinimumInclusive:
                        true,
                    Maximum:
                        1000.0,
                    MaximumInclusive:
                        true),

            VolcanismRequirement =
                ExobiologyVolcanismRequirement.ContainsAny,

            VolcanismContainsAny =
                new[]
                {
                    "water"
                },

            MinimumAtmosphereComponentPercent =
                new Dictionary<string, double>
                {
                    ["SulphurDioxide"] =
                        5.0
                }
        };
    }


    private static BodyEnvironmentFacts Body()
    {
        return new BodyEnvironmentFacts(
            Key:
                new BodyEnvironmentKey(
                    TestSystemAddress,
                    7),
            BodyName:
                "CODEX-05 varied synthetic environment",
            PlanetClass:
                "Rocky body",
            Atmosphere:
                "thin carbon dioxide atmosphere",
            AtmosphereType:
                "CarbonDioxide",
            AtmosphereComposition:
                new[]
                {
                    new AtmosphericConstituent(
                        "CarbonDioxide",
                        90.0),

                    new AtmosphericConstituent(
                        "SulphurDioxide",
                        10.0)
                },
            Volcanism:
                "Minor Water Magma",
            SurfaceTemperature:
                175.0,
            SurfaceGravity:
                0.20 *
                StandardGravityMetersPerSecondSquared,
            SurfacePressure:
                500.0,
            Landable:
                true,
            MassEM:
                0.05,
            Radius:
                2_000_000.0,
            LatestObservedAtUtc:
                DateTimeOffset.Parse(
                    "2026-08-22T03:30:00Z"));
    }


    private static GalacticRegion StandardRegion()
    {
        return Region(
            TestSystemAddress,
            18,
            "Inner Orion Spur");
    }


    private static GalacticRegion Region(
        long systemAddress,
        int regionId,
        string regionName)
    {
        return new GalacticRegion(
            SystemAddress:
                systemAddress,
            RegionId:
                regionId,
            RegionName:
                regionName);
    }
}