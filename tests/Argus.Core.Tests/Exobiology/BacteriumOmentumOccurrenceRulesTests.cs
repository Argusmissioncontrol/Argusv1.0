using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class BacteriumOmentumOccurrenceRulesTests
{
    [Fact]
    public void Omentum_RetainsDsnBaselineAndAddsSourcedNitrogenPath()
    {
        ExobiologyOccurrenceRule rule =
            OmentumRule();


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


        Assert.Null(
            dsn.ProvenanceSource);

        Assert.Equal(
            "Deep Space Network",
            rule.Source);


        ExobiologyOccurrenceConditionSet nitrogen =
            Assert.Single(
                paths,
                path =>
                    path.AtmosphereTypes.SequenceEqual(
                        new[]
                        {
                            "Nitrogen"
                        }));


        Assert.Equal(
            new[]
            {
                "Icy body"
            },
            nitrogen.PlanetClasses);

        Assert.Equal(
            ExobiologyVolcanismRequirement.ContainsAny,
            nitrogen.VolcanismRequirement);

        Assert.Equal(
            new[]
            {
                "nitrogen",
                "ammonia"
            },
            nitrogen.VolcanismContainsAny);

        Assert.Equal(
            "EDMC-BioScan + Canonn Research",
            nitrogen.ProvenanceSource);

        Assert.Equal(
            "BioScan v2.9.1 / 9673d0b; Canonn data 30 Sep 3311",
            nitrogen.ProvenanceVersionOrDate);


        // CODEX-03:
        //
        // BioScan owns narrower empirical predictor boundaries.
        //
        // This ARGUS refinement does not promote those empirical extrema
        // into universal biological law.

        Assert.Null(
            nitrogen.SurfaceTemperatureK);

        Assert.Null(
            nitrogen.SurfaceGravityG);

        Assert.Null(
            nitrogen.SurfacePressurePa);


        Assert.Equal(
            ExobiologyOccurrenceCoverage.Partial,
            rule.Coverage);
    }


    [Fact]
    public void Omentum_NitrogenIcyBodyWithQualifyingVolcanism_IsEligible()
    {
        ExobiologyOccurrenceMatch result =
            OmentumMatch(
                NitrogenBody(
                    volcanism:
                        "Minor Nitrogen Magma"));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            result.Status);
    }


    [Fact]
    public void Omentum_NitrogenWithoutQualifyingVolcanism_RemainsUnsupportedNotDisproven()
    {
        ExobiologyOccurrenceMatch result =
            OmentumMatch(
                NitrogenBody(
                    volcanism:
                        "Minor Water Magma"));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    private static ExobiologyOccurrenceRule OmentumRule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                    "Bacterium Omentum");
    }


    private static ExobiologyOccurrenceMatch OmentumMatch(
        BodyEnvironmentFacts body)
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.Evaluate(
                body,
                ExobiologyGenus.Bacterium),
            match =>
                match.Rule.SpeciesName ==
                    "Bacterium Omentum");
    }


    private static BodyEnvironmentFacts NitrogenBody(
        string volcanism)
    {
        return new BodyEnvironmentFacts(
            Key:
                new BodyEnvironmentKey(
                    990000000001,
                    7),
            BodyName:
                "CODEX-03 Omentum synthetic body",
            PlanetClass:
                "Icy body",
            Atmosphere:
                "thin nitrogen atmosphere",
            AtmosphereType:
                "Nitrogen",
            AtmosphereComposition:
                new[]
                {
                    new AtmosphericConstituent(
                        "Nitrogen",
                        100.0)
                },
            Volcanism:
                volcanism,
            SurfaceTemperature:
                70.0,
            SurfaceGravity:
                9.80665 * 0.23,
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
                    "2026-08-18T12:00:00Z"));
    }
}