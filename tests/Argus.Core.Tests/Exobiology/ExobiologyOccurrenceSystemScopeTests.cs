using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

public sealed class ExobiologyOccurrenceSystemScopeTests
{
    private const long TestSystemAddress =
        84256101090;


    [Fact]
    public void NoExactSystemRestriction_RemainsEligible()
    {
        var condition =
            new ExobiologyOccurrenceConditionSet();


        ExobiologyOccurrenceConditionEvaluation result =
            ExobiologyOccurrenceConditionEvaluator.Evaluate(
                Body(
                    TestSystemAddress),
                condition);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void MatchingRequiredSystem_IsEligible()
    {
        var condition =
            new ExobiologyOccurrenceConditionSet
            {
                RequiredSystemAddress =
                    TestSystemAddress
            };


        ExobiologyOccurrenceConditionEvaluation result =
            ExobiologyOccurrenceConditionEvaluator.Evaluate(
                Body(
                    TestSystemAddress),
                condition);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void WrongRequiredSystem_UnderCompleteCoverage_IsIneligible()
    {
        var condition =
            new ExobiologyOccurrenceConditionSet
            {
                RequiredSystemAddress =
                    TestSystemAddress
            };


        ExobiologyOccurrenceConditionEvaluation result =
            ExobiologyOccurrenceConditionEvaluator.EvaluateAny(
                Body(
                    TestSystemAddress + 1),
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
    public void WrongRequiredSystem_UnderPartialCoverage_IsUnsupportedButNotDisproven()
    {
        var condition =
            new ExobiologyOccurrenceConditionSet
            {
                RequiredSystemAddress =
                    TestSystemAddress
            };


        ExobiologyOccurrenceConditionEvaluation result =
            ExobiologyOccurrenceConditionEvaluator.EvaluateAny(
                Body(
                    TestSystemAddress + 1),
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


    private static BodyEnvironmentFacts Body(
        long systemAddress)
    {
        return new BodyEnvironmentFacts(
            Key:
                new BodyEnvironmentKey(
                    systemAddress,
                    28),
            BodyName:
                "ARGUS Test Body",
            PlanetClass:
                "Rocky body",
            Atmosphere:
                "thin carbon dioxide atmosphere",
            AtmosphereType:
                "CarbonDioxide",
            AtmosphereComposition:
                Array.Empty<AtmosphericConstituent>(),
            Volcanism:
                string.Empty,
            SurfaceTemperature:
                300.0,
            SurfaceGravity:
                1.0,
            SurfacePressure:
                100.0,
            Landable:
                true,
            MassEM:
                0.1,
            Radius:
                1000000.0,
            LatestObservedAtUtc:
                DateTimeOffset.Parse(
                    "2026-08-17T20:00:00Z"));
    }
}