using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

public sealed class ExobiologyOccurrenceConditionEvaluatorTests
{
    [Fact]
    public void MultiplePaths_AnyEligiblePathWins()
    {
        ExobiologyOccurrenceConditionEvaluation result =
            ExobiologyOccurrenceConditionEvaluator.EvaluateAny(
                PlanetA(),
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        AtmosphereTypes =
                            new[]
                            {
                                "CarbonDioxide"
                            }
                    },

                    new ExobiologyOccurrenceConditionSet
                    {
                        AtmosphereTypes =
                            new[]
                            {
                                "Ammonia"
                            }
                    }
                },
                ExobiologyOccurrenceCoverage.Complete);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            result.Status);
    }


    [Fact]
    public void CompleteCoverage_AllPathsDefinitelyFail_IsIneligible()
    {
        ExobiologyOccurrenceConditionEvaluation result =
            ExobiologyOccurrenceConditionEvaluator.EvaluateAny(
                PlanetA(),
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        AtmosphereTypes =
                            new[]
                            {
                                "CarbonDioxide"
                            }
                    },

                    new ExobiologyOccurrenceConditionSet
                    {
                        AtmosphereTypes =
                            new[]
                            {
                                "Methane"
                            }
                    }
                },
                ExobiologyOccurrenceCoverage.Complete);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Ineligible,
            result.Status);
    }


    [Fact]
    public void PartialCoverage_AllKnownPathsFail_RemainsIndeterminate()
    {
        ExobiologyOccurrenceConditionEvaluation result =
            ExobiologyOccurrenceConditionEvaluator.EvaluateAny(
                PlanetA(),
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        AtmosphereTypes =
                            new[]
                            {
                                "CarbonDioxide"
                            }
                    }
                },
                ExobiologyOccurrenceCoverage.Partial);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            result.Status);
    }


    [Fact]
    public void MissingEvidenceOnAlternativePath_PreventsFalseIneligibility()
    {
        BodyEnvironmentFacts body =
            PlanetA() with
            {
                SurfacePressure =
                    null
            };


        ExobiologyOccurrenceConditionEvaluation result =
            ExobiologyOccurrenceConditionEvaluator.EvaluateAny(
                body,
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        AtmosphereTypes =
                            new[]
                            {
                                "CarbonDioxide"
                            }
                    },

                    new ExobiologyOccurrenceConditionSet
                    {
                        AtmosphereTypes =
                            new[]
                            {
                                "Ammonia"
                            },

                        SurfacePressurePa =
                            new ExobiologyNumericConstraint(
                                Minimum:
                                    100.0)
                    }
                },
                ExobiologyOccurrenceCoverage.Complete);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            result.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.SurfacePressure),
            result.MissingFacts);
    }


    [Fact]
    public void NumericConstraint_PreservesInclusiveAndExclusiveBoundaries()
    {
        var condition =
            new ExobiologyOccurrenceConditionSet
            {
                SurfaceTemperatureK =
                    new ExobiologyNumericConstraint(
                        Minimum:
                            165.0,
                        MinimumInclusive:
                            false,
                        Maximum:
                            177.0,
                        MaximumInclusive:
                            true)
            };


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Ineligible,
            ExobiologyOccurrenceConditionEvaluator.Evaluate(
                PlanetA() with
                {
                    SurfaceTemperature =
                        165.0
                },
                condition).Status);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            ExobiologyOccurrenceConditionEvaluator.Evaluate(
                PlanetA() with
                {
                    SurfaceTemperature =
                        165.1
                },
                condition).Status);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            ExobiologyOccurrenceConditionEvaluator.Evaluate(
                PlanetA() with
                {
                    SurfaceTemperature =
                        177.0
                },
                condition).Status);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Ineligible,
            ExobiologyOccurrenceConditionEvaluator.Evaluate(
                PlanetA() with
                {
                    SurfaceTemperature =
                        177.1
                },
                condition).Status);
    }


    [Fact]
    public void GravityConstraint_ConvertsFrontierMetersPerSecondSquaredToG()
    {
        var condition =
            new ExobiologyOccurrenceConditionSet
            {
                SurfaceGravityG =
                    new ExobiologyNumericConstraint(
                        Maximum:
                            0.27)
            };


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            ExobiologyOccurrenceConditionEvaluator.Evaluate(
                PlanetA(),
                condition).Status);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Ineligible,
            ExobiologyOccurrenceConditionEvaluator.Evaluate(
                PlanetA() with
                {
                    SurfaceGravity =
                        3.0
                },
                condition).Status);
    }


    [Fact]
    public void Volcanism_NullIsMissingButEmptyStringIsAuthoritativeNone()
    {
        var condition =
            new ExobiologyOccurrenceConditionSet
            {
                VolcanismRequirement =
                    ExobiologyVolcanismRequirement.None
            };


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            ExobiologyOccurrenceConditionEvaluator.Evaluate(
                PlanetA(),
                condition).Status);


        ExobiologyOccurrenceConditionEvaluation missing =
            ExobiologyOccurrenceConditionEvaluator.Evaluate(
                PlanetA() with
                {
                    Volcanism =
                        null
                },
                condition);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            missing.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.Volcanism),
            missing.MissingFacts);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Ineligible,
            ExobiologyOccurrenceConditionEvaluator.Evaluate(
                PlanetA() with
                {
                    Volcanism =
                        "water volcanism"
                },
                condition).Status);
    }


    [Fact]
    public void AtmosphereComposition_NullAndEmptyHaveDifferentMeaning()
    {
        var condition =
            new ExobiologyOccurrenceConditionSet
            {
                MinimumAtmosphereComponentPercent =
                    new Dictionary<string, double>
                    {
                        ["Ammonia"] =
                            50.0
                    }
            };


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            ExobiologyOccurrenceConditionEvaluator.Evaluate(
                PlanetA(),
                condition).Status);


        ExobiologyOccurrenceConditionEvaluation missing =
            ExobiologyOccurrenceConditionEvaluator.Evaluate(
                PlanetA() with
                {
                    AtmosphereComposition =
                        null
                },
                condition);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            missing.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.AtmosphereComposition),
            missing.MissingFacts);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Ineligible,
            ExobiologyOccurrenceConditionEvaluator.Evaluate(
                PlanetA() with
                {
                    AtmosphereComposition =
                        Array.Empty<AtmosphericConstituent>()
                },
                condition).Status);
    }

    [Fact]
    public void ExcludedAtmosphere_KnownExcludedType_IsIneligible()
    {
        var condition =
            new ExobiologyOccurrenceConditionSet
            {
                ExcludedAtmosphereTypes =
                    new[]
                    {
                        "Helium"
                    }
            };


        ExobiologyOccurrenceConditionEvaluation result =
            ExobiologyOccurrenceConditionEvaluator.Evaluate(
                PlanetA() with
                {
                    AtmosphereType =
                        "Helium"
                },
                condition);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Ineligible,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void ExcludedAtmosphere_KnownDifferentType_IsEligible()
    {
        var condition =
            new ExobiologyOccurrenceConditionSet
            {
                ExcludedAtmosphereTypes =
                    new[]
                    {
                        "Helium"
                    }
            };


        ExobiologyOccurrenceConditionEvaluation result =
            ExobiologyOccurrenceConditionEvaluator.Evaluate(
                PlanetA(),
                condition);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void ExcludedAtmosphere_MissingAtmosphereType_IsIndeterminate()
    {
        var condition =
            new ExobiologyOccurrenceConditionSet
            {
                ExcludedAtmosphereTypes =
                    new[]
                    {
                        "Helium"
                    }
            };


        ExobiologyOccurrenceConditionEvaluation result =
            ExobiologyOccurrenceConditionEvaluator.Evaluate(
                PlanetA() with
                {
                    AtmosphereType =
                        null
                },
                condition);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            result.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.AtmosphereType),
            result.MissingFacts);
    }
    private static BodyEnvironmentFacts PlanetA()
    {
        return new BodyEnvironmentFacts(
            Key:
                new BodyEnvironmentKey(
                    84256101090,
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
