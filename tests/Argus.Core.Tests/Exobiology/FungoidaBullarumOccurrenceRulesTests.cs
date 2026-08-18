using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class FungoidaBullarumOccurrenceRulesTests
{
    [Fact]
    public void Bullarum_RetainsDsnBaselineAndAddsSourcedNitrogenPath()
    {
        ExobiologyOccurrenceRule rule =
            BullarumRule();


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
                            "Argon",
                            "ArgonRich"
                        }));


        Assert.NotNull(
            dsn.SurfaceGravityG);

        Assert.Equal(
            0.27,
            dsn.SurfaceGravityG.Maximum);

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
                "Rocky ice body"
            },
            nitrogen.PlanetClasses);

        Assert.Equal(
            ExobiologyVolcanismRequirement.None,
            nitrogen.VolcanismRequirement);

        Assert.Empty(
            nitrogen.VolcanismContainsAny);

        Assert.Equal(
            "EDMC-BioScan + Canonn Research",
            nitrogen.ProvenanceSource);

        Assert.Equal(
            "BioScan v2.9.1; Canonn data 30 Sep 3311",
            nitrogen.ProvenanceVersionOrDate);


        // CODEX-03:
        //
        // BioScan contains empirical predictor ranges.
        // Canonn also publishes observed extrema.
        //
        // ARGUS does not promote those dataset boundaries into
        // universal biological truth on this alternative path.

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
    public void Bullarum_ExistingArgonBaseline_RemainsEligible()
    {
        ExobiologyOccurrenceMatch result =
            BullarumMatch(
                Body(
                    atmosphereType:
                        "Argon",
                    planetClass:
                        "Rocky ice body",
                    volcanism:
                        string.Empty));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            result.Status);
    }


    [Fact]
    public void Bullarum_NitrogenRockyIceWithoutVolcanism_IsEligible()
    {
        ExobiologyOccurrenceMatch result =
            BullarumMatch(
                Body(
                    atmosphereType:
                        "Nitrogen",
                    planetClass:
                        "Rocky ice body",
                    volcanism:
                        string.Empty));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            result.Status);
    }


    [Fact]
    public void Bullarum_NitrogenWithVolcanism_RemainsUnsupportedNotDisproven()
    {
        ExobiologyOccurrenceMatch result =
            BullarumMatch(
                Body(
                    atmosphereType:
                        "Nitrogen",
                    planetClass:
                        "Rocky ice body",
                    volcanism:
                        "Minor Water Geysers"));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void Bullarum_NitrogenWrongBodyClass_RemainsUnsupportedNotDisproven()
    {
        ExobiologyOccurrenceMatch result =
            BullarumMatch(
                Body(
                    atmosphereType:
                        "Nitrogen",
                    planetClass:
                        "High metal content body",
                    volcanism:
                        string.Empty));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    private static ExobiologyOccurrenceRule BullarumRule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                    "Fungoida Bullarum");
    }


    private static ExobiologyOccurrenceMatch BullarumMatch(
        BodyEnvironmentFacts body)
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.Evaluate(
                body,
                ExobiologyGenus.Fungoida),
            match =>
                match.Rule.SpeciesName ==
                    "Fungoida Bullarum");
    }


    private static BodyEnvironmentFacts Body(
        string atmosphereType,
        string planetClass,
        string volcanism)
    {
        return new BodyEnvironmentFacts(
            Key:
                new BodyEnvironmentKey(
                    990000000005,
                    11),
            BodyName:
                "CODEX-03 Bullarum synthetic body",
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

            // About 0.20 g.
            SurfaceGravity:
                9.80665 * 0.20,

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
                    "2026-08-18T18:00:00Z"));
    }
}