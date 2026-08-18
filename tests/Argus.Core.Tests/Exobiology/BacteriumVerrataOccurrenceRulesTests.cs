using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class BacteriumVerrataOccurrenceRulesTests
{
    [Fact]
    public void Verrata_RetainsDsnBaselineAndAddsSourcedArgonPath()
    {
        ExobiologyOccurrenceRule rule =
            VerrataRule();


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
                "water"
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
                "water"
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
        // BioScan carries narrower empirical predictor boundaries.
        //
        // ARGUS does not promote those dataset-derived extrema into
        // universal biological truth here.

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
    public void Verrata_ExistingNeonBaseline_RemainsEligible()
    {
        ExobiologyOccurrenceMatch result =
            VerrataMatch(
                Body(
                    atmosphereType:
                        "Neon",
                    planetClass:
                        "Icy body",
                    volcanism:
                        "Minor Water Geysers"));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            result.Status);
    }


    [Fact]
    public void Verrata_ArgonIcyWithWaterVolcanism_IsEligible()
    {
        ExobiologyOccurrenceMatch result =
            VerrataMatch(
                Body(
                    atmosphereType:
                        "Argon",
                    planetClass:
                        "Icy body",
                    volcanism:
                        "Minor Water Magma"));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            result.Status);
    }


    [Fact]
    public void Verrata_ArgonRockyIceWithWaterVolcanism_IsEligible()
    {
        ExobiologyOccurrenceMatch result =
            VerrataMatch(
                Body(
                    atmosphereType:
                        "Argon",
                    planetClass:
                        "Rocky ice body",
                    volcanism:
                        "Major Water Geysers"));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            result.Status);
    }


    [Fact]
    public void Verrata_ArgonWrongBodyClass_RemainsUnsupportedNotDisproven()
    {
        ExobiologyOccurrenceMatch result =
            VerrataMatch(
                Body(
                    atmosphereType:
                        "Argon",
                    planetClass:
                        "High metal content body",
                    volcanism:
                        "Minor Water Magma"));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void Verrata_ArgonWrongVolcanism_RemainsUnsupportedNotDisproven()
    {
        ExobiologyOccurrenceMatch result =
            VerrataMatch(
                Body(
                    atmosphereType:
                        "Argon",
                    planetClass:
                        "Icy body",
                    volcanism:
                        "Minor Methane Magma"));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    private static ExobiologyOccurrenceRule VerrataRule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                    "Bacterium Verrata");
    }


    private static ExobiologyOccurrenceMatch VerrataMatch(
        BodyEnvironmentFacts body)
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.Evaluate(
                body,
                ExobiologyGenus.Bacterium),
            match =>
                match.Rule.SpeciesName ==
                    "Bacterium Verrata");
    }


    private static BodyEnvironmentFacts Body(
        string atmosphereType,
        string planetClass,
        string volcanism)
    {
        return new BodyEnvironmentFacts(
            Key:
                new BodyEnvironmentKey(
                    990000000004,
                    10),
            BodyName:
                "CODEX-03 Verrata synthetic body",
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
                    "2026-08-18T17:00:00Z"));
    }
}