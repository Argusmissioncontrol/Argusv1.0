using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class BacteriumScopulumOccurrenceRulesTests
{
    [Fact]
    public void Scopulum_RetainsDsnBaselineAndAddsSourcedArgonPath()
    {
        ExobiologyOccurrenceRule rule =
            ScopulumRule();


        IReadOnlyList<ExobiologyOccurrenceConditionSet> paths =
            Assert.IsAssignableFrom<
                IReadOnlyList<ExobiologyOccurrenceConditionSet>>(
                    rule.ConditionSets);


        Assert.Equal(
            2,
            paths.Count);


        ExobiologyOccurrenceConditionSet dsn =
            Assert.Single(
                paths,
                path =>
                    path.AtmosphereTypes.SequenceEqual(
                        new[]
                        {
                            "Neon",
                            "NeonRich"
                        }));


        Assert.Equal(
            ExobiologyVolcanismRequirement.ContainsAny,
            dsn.VolcanismRequirement);

        Assert.Equal(
            new[]
            {
                "carbon",
                "methane"
            },
            dsn.VolcanismContainsAny);

        Assert.Null(
            dsn.ProvenanceSource);

        Assert.Equal(
            "Deep Space Network",
            rule.Source);


        ExobiologyOccurrenceConditionSet argon =
            Assert.Single(
                paths,
                path =>
                    path.AtmosphereTypes.SequenceEqual(
                        new[]
                        {
                            "Argon"
                        }));


        Assert.Equal(
            new[]
            {
                "Icy body",
                "Rocky ice body"
            },
            argon.PlanetClasses);

        Assert.Equal(
            ExobiologyVolcanismRequirement.ContainsAny,
            argon.VolcanismRequirement);

        Assert.Equal(
            new[]
            {
                "carbon dioxide",
                "methane"
            },
            argon.VolcanismContainsAny);

        Assert.Equal(
            "EDMC-BioScan + Canonn Research",
            argon.ProvenanceSource);

        Assert.Equal(
            "BioScan v2.9.1; Canonn data 30 Sep 3311",
            argon.ProvenanceVersionOrDate);


        // CODEX-03:
        //
        // The empirical predictor carries narrower numeric bounds.
        //
        // ARGUS does not promote those dataset-derived numbers into
        // universal biological law in this refinement.

        Assert.Null(
            argon.SurfaceTemperatureK);

        Assert.Null(
            argon.SurfaceGravityG);

        Assert.Null(
            argon.SurfacePressurePa);


        Assert.Equal(
            ExobiologyOccurrenceCoverage.Partial,
            rule.Coverage);
    }


    [Fact]
    public void Scopulum_ExistingNeonBaseline_RemainsEligible()
    {
        ExobiologyOccurrenceMatch result =
            ScopulumMatch(
                Body(
                    atmosphereType:
                        "Neon",
                    planetClass:
                        "Icy body",
                    volcanism:
                        "Minor Methane Magma"));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            result.Status);
    }


    [Fact]
    public void Scopulum_ArgonIcyWithCarbonDioxideVolcanism_IsEligible()
    {
        ExobiologyOccurrenceMatch result =
            ScopulumMatch(
                Body(
                    atmosphereType:
                        "Argon",
                    planetClass:
                        "Icy body",
                    volcanism:
                        "Minor Carbon Dioxide Geysers"));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            result.Status);
    }


    [Fact]
    public void Scopulum_ArgonRockyIceWithMethaneVolcanism_IsEligible()
    {
        ExobiologyOccurrenceMatch result =
            ScopulumMatch(
                Body(
                    atmosphereType:
                        "Argon",
                    planetClass:
                        "Rocky ice body",
                    volcanism:
                        "Minor Methane Magma"));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            result.Status);
    }


    [Fact]
    public void Scopulum_ArgonWrongBodyClass_RemainsUnsupportedNotDisproven()
    {
        ExobiologyOccurrenceMatch result =
            ScopulumMatch(
                Body(
                    atmosphereType:
                        "Argon",
                    planetClass:
                        "High metal content body",
                    volcanism:
                        "Minor Carbon Dioxide Geysers"));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    private static ExobiologyOccurrenceRule ScopulumRule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                    "Bacterium Scopulum");
    }


    private static ExobiologyOccurrenceMatch ScopulumMatch(
        BodyEnvironmentFacts body)
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.Evaluate(
                body,
                ExobiologyGenus.Bacterium),
            match =>
                match.Rule.SpeciesName ==
                    "Bacterium Scopulum");
    }


    private static BodyEnvironmentFacts Body(
        string atmosphereType,
        string planetClass,
        string volcanism)
    {
        return new BodyEnvironmentFacts(
            Key:
                new BodyEnvironmentKey(
                    990000000003,
                    9),
            BodyName:
                "CODEX-03 Scopulum synthetic body",
            PlanetClass:
                planetClass,
            Atmosphere:
                $"thin {atmosphereType} atmosphere",
            AtmosphereType:
                atmosphereType,
            AtmosphereComposition:
                new[]
                {
                    new AtmosphericConstituent(
                        atmosphereType,
                        100.0)
                },
            Volcanism:
                volcanism,
            SurfaceTemperature:
                70.0,
            SurfaceGravity:
                9.80665 * 0.2,
            SurfacePressure:
                100.0,
            Landable:
                true,
            MassEM:
                0.05,
            Radius:
                1800000.0,
            LatestObservedAtUtc:
                DateTimeOffset.Parse(
                    "2026-08-18T16:00:00Z"));
    }
}