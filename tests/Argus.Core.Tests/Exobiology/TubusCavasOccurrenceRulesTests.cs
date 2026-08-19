using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class TubusCavasOccurrenceRulesTests
{
    private const long TestSystemAddress =
        990000000503;

    private const double StandardGravityMetersPerSecondSquared =
        9.80665;


    [Fact]
    public void Cavas_CarriesReconciledConservativePartialPath()
    {
        ExobiologyOccurrenceRule rule =
            Rule();


        Assert.Equal(
            "$Codex_Ent_Tubus_03",
            rule.SpeciesId);

        Assert.Equal(
            "Tubus Cavas",
            rule.SpeciesName);

        Assert.Equal(
            ExobiologyGenus.Tubus,
            rule.Genus);

        Assert.Equal(
            ExobiologyOccurrenceConfidence.SpecialistReference,
            rule.Confidence);

        Assert.Equal(
            ExobiologyOccurrenceCoverage.Partial,
            rule.Coverage);


        IReadOnlyList<ExobiologyOccurrenceConditionSet> paths =
            Assert.IsAssignableFrom<
                IReadOnlyList<ExobiologyOccurrenceConditionSet>>(
                    rule.ConditionSets);


        ExobiologyOccurrenceConditionSet path =
            Assert.Single(
                paths);


        Assert.Equal(
            new[]
            {
                "CarbonDioxide"
            },
            path.AtmosphereTypes);


        Assert.Equal(
            new[]
            {
                "Rocky body"
            },
            path.PlanetClasses);


        ExobiologyNumericConstraint temperature =
            Assert.IsType<ExobiologyNumericConstraint>(
                path.SurfaceTemperatureK);

        Assert.Equal(
            160.0,
            temperature.Minimum);

        Assert.True(
            temperature.MinimumInclusive);

        Assert.Equal(
            190.0,
            temperature.Maximum);

        Assert.True(
            temperature.MaximumInclusive);


        ExobiologyNumericConstraint gravity =
            Assert.IsType<ExobiologyNumericConstraint>(
                path.SurfaceGravityG);

        Assert.Null(
            gravity.Minimum);

        Assert.Equal(
            0.15,
            gravity.Maximum);

        Assert.True(
            gravity.MaximumInclusive);


        Assert.Equal(
            new[]
            {
                1,
                4,
                9,
                26
            },
            path.GalacticRegionIds);

        Assert.Empty(
            path.ExcludedGalacticRegionIds);


        Assert.Null(
            path.SurfacePressurePa);

        Assert.Equal(
            ExobiologyVolcanismRequirement.Unspecified,
            path.VolcanismRequirement);


        Assert.Equal(
            "Deep Space Network + Canonn Research + EDMC-BioScan",
            path.ProvenanceSource);


        string provenance =
            Assert.IsType<string>(
                path.ProvenanceNotes);

        Assert.Contains(
            "CarbonDioxideRich",
            provenance);

        Assert.Contains(
            "0.152 g",
            provenance);

        Assert.Contains(
            "0.17 G",
            provenance);

        Assert.Contains(
            "196.25 K",
            provenance);

        Assert.Contains(
            "197 K",
            provenance);

        Assert.Contains(
            "not promoted",
            provenance);


        ExobiologyValueEntry value =
            Assert.IsType<ExobiologyValueEntry>(
                ExobiologyValueCatalogue.Find(
                    rule.SpeciesId));

        Assert.Equal(
            "Tubus Cavas",
            value.SpeciesName);

        Assert.Equal(
            11_873_200,
            value.BaseValue);


        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Tubus));
    }


    [Theory]
    [InlineData(1, "Galactic Centre")]
    [InlineData(4, "Odin's Hold")]
    [InlineData(9, "Inner Scutum-Centaurus Arm")]
    [InlineData(26, "Outer Scutum-Centaurus Arm")]
    public void Cavas_SupportedCanonicalRegions_AreEligible(
        int regionId,
        string regionName)
    {
        ExobiologyOccurrenceMatch match =
            Match(
                region:
                    Region(
                        regionId,
                        regionName));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Theory]
    [InlineData(160.0)]
    [InlineData(190.0)]
    public void Cavas_InclusiveTemperatureBoundaries_AreEligible(
        double temperatureK)
    {
        ExobiologyOccurrenceMatch match =
            Match(
                temperatureK:
                    temperatureK);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Cavas_AboveConservativeTemperatureCeiling_RemainsIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                temperatureK:
                    196.25);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Cavas_BelowConservativeTemperatureFloor_RemainsIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                temperatureK:
                    159.99);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Cavas_AtPointOneFiveG_IsEligible()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                gravityG:
                    0.15);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Cavas_BioScanPointOneFiveTwoG_RemainsIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                gravityG:
                    0.152);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Cavas_CarbonDioxideRich_RemainsIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                atmosphereType:
                    "CarbonDioxideRich");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Cavas_UnsupportedBodyClass_RemainsIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                planetClass:
                    "High metal content body");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Cavas_UnrelatedKnownRegion_RemainsIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                region:
                    Region(
                        18,
                        "Inner Orion Spur"));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Theory]
    [InlineData("")]
    [InlineData("Minor Water Geysers")]
    public void Cavas_Volcanism_IsNotMadeMandatory(
        string volcanism)
    {
        ExobiologyOccurrenceMatch match =
            Match(
                volcanism:
                    volcanism);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Cavas_MissingTemperatureKnowledge_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                temperatureK:
                    null);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.SurfaceTemperature),
            match.MissingFacts);
    }


    [Fact]
    public void Cavas_MissingAtmosphereKnowledge_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                atmosphereType:
                    null);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.AtmosphereType),
            match.MissingFacts);
    }


    private static ExobiologyOccurrenceRule Rule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                    "Tubus Cavas");
    }


    private static ExobiologyOccurrenceMatch Match(
        string planetClass = "Rocky body",
        string? atmosphereType = "CarbonDioxide",
        double? temperatureK = 175.0,
        double? gravityG = 0.10,
        string volcanism = "",
        GalacticRegion? region = null)
    {
        BodyEnvironmentFacts body =
            new BodyEnvironmentFacts(
                Key:
                    new BodyEnvironmentKey(
                        TestSystemAddress,
                        5),
                BodyName:
                    "CODEX-04 Tubus Cavas synthetic body",
                PlanetClass:
                    planetClass,
                Atmosphere:
                    atmosphereType is null
                        ? null
                        : $"thin {atmosphereType} atmosphere",
                AtmosphereType:
                    atmosphereType,
                AtmosphereComposition:
                    atmosphereType is null
                        ? null
                        : new[]
                        {
                            new AtmosphericConstituent(
                                atmosphereType,
                                100.0)
                        },
                Volcanism:
                    volcanism,
                SurfaceTemperature:
                    temperatureK,
                SurfaceGravity:
                    gravityG.HasValue
                        ? gravityG.Value *
                            StandardGravityMetersPerSecondSquared
                        : null,
                SurfacePressure:
                    500.0,
                Landable:
                    true,
                MassEM:
                    0.01,
                Radius:
                    1_000_000.0,
                LatestObservedAtUtc:
                    DateTimeOffset.Parse(
                        "2026-08-19T20:45:00Z"));


        GalacticRegion effectiveRegion =
            region ??
            Region(
                9,
                "Inner Scutum-Centaurus Arm");


        ExobiologyOccurrenceContext context =
            new ExobiologyOccurrenceContext(
                Body:
                    body,
                GalacticRegion:
                    effectiveRegion);


        return Assert.Single(
            ExobiologyOccurrenceCatalogue.Evaluate(
                context,
                ExobiologyGenus.Tubus),
            match =>
                match.Rule.SpeciesName ==
                    "Tubus Cavas");
    }


    private static GalacticRegion Region(
        int regionId,
        string regionName)
    {
        return new GalacticRegion(
            SystemAddress:
                TestSystemAddress,
            RegionId:
                regionId,
            RegionName:
                regionName);
    }
}
