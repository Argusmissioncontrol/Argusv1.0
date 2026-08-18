using Argus.Core;

namespace Argus.Core.Tests;


public sealed class ExobiologyOccurrenceConditionProvenanceTests
{
    [Fact]
    public void PathSpecificProvenance_IsRetainedAsKnowledgeMetadata()
    {
        var condition =
            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "Ammonia"
                    },

                ProvenanceSource =
                    "Canonn",

                ProvenanceVersionOrDate =
                    "researched 2026-08-18",

                ProvenanceNotes =
                    "Independent empirical occurrence path."
            };


        Assert.Equal(
            "Canonn",
            condition.ProvenanceSource);

        Assert.Equal(
            "researched 2026-08-18",
            condition.ProvenanceVersionOrDate);

        Assert.Equal(
            "Independent empirical occurrence path.",
            condition.ProvenanceNotes);
    }


    [Fact]
    public void PathSpecificProvenance_DoesNotChangeEligibilitySemantics()
    {
        var withoutProvenance =
            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "Ammonia"
                    }
            };


        var withProvenance =
            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "Ammonia"
                    },

                ProvenanceSource =
                    "Canonn",

                ProvenanceVersionOrDate =
                    "researched 2026-08-18",

                ProvenanceNotes =
                    "Metadata only."
            };


        BodyEnvironmentFacts body =
            PlanetA();


        ExobiologyOccurrenceConditionEvaluation baseline =
            ExobiologyOccurrenceConditionEvaluator.Evaluate(
                body,
                withoutProvenance);

        ExobiologyOccurrenceConditionEvaluation documented =
            ExobiologyOccurrenceConditionEvaluator.Evaluate(
                body,
                withProvenance);


        Assert.Equal(
            baseline.Status,
            documented.Status);

        Assert.Equal(
            baseline.MissingFacts,
            documented.MissingFacts);

        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            documented.Status);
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