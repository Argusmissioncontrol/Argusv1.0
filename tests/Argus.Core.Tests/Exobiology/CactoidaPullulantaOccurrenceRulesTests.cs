using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class CactoidaPullulantaOccurrenceRulesTests
{
    private const long TestSystemAddress =
        990000000204;

    private const double StandardGravityMetersPerSecondSquared =
        9.80665;


    [Fact]
    public void Pullulanta_CarriesConservativePerseusPartialPath()
    {
        ExobiologyOccurrenceRule rule =
            Rule();


        Assert.Equal(
            "$Codex_Ent_Cactoid_04",
            rule.SpeciesId);

        Assert.Equal(
            "Cactoida Pullulanta",
            rule.SpeciesName);

        Assert.Equal(
            ExobiologyGenus.Cactoida,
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
                "Rocky body",
                "High metal content body"
            },
            path.PlanetClasses);


        ExobiologyNumericConstraint temperature =
            Assert.IsType<ExobiologyNumericConstraint>(
                path.SurfaceTemperatureK);

        Assert.Equal(
            180.0,
            temperature.Minimum);

        Assert.True(
            temperature.MinimumInclusive);

        Assert.Equal(
            195.0,
            temperature.Maximum);

        Assert.True(
            temperature.MaximumInclusive);


        ExobiologyNumericConstraint gravity =
            Assert.IsType<ExobiologyNumericConstraint>(
                path.SurfaceGravityG);

        Assert.Equal(
            0.27,
            gravity.Maximum);

        Assert.False(
            gravity.MaximumInclusive);


        Assert.Equal(
            new[]
            {
                1,
                3,
                30
            },
            path.GalacticRegionIds);


        Assert.Equal(
            "Canonn Research + EDMC-BioScan + Deep Space Network",
            path.ProvenanceSource);


        string notes =
            Assert.IsType<string>(
                path.ProvenanceNotes);

        Assert.Contains(
            "CarbonDioxideRich",
            notes);

        Assert.Contains(
            "not promoted",
            notes);

        Assert.Contains(
            "195.39 K",
            notes);

        Assert.Contains(
            "197 K",
            notes);

        Assert.Contains(
            "0.276 g",
            notes);


        ExobiologyValueEntry value =
            Assert.IsType<ExobiologyValueEntry>(
                ExobiologyValueCatalogue.Find(
                    rule.SpeciesId));

        Assert.Equal(
            "Cactoida Pullulanta",
            value.SpeciesName);

        Assert.Equal(
            3_667_600,
            value.BaseValue);


        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Cactoida));
    }


    [Fact]
    public void Pullulanta_RockyPerseus_IsEligible()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Region(
                    30,
                    "Perseus Arm"),
                planetClass:
                    "Rocky body");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Pullulanta_HighMetalContentPerseus_IsEligible()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Region(
                    30,
                    "Perseus Arm"),
                planetClass:
                    "High metal content body");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Theory]
    [InlineData(1, "Galactic Centre")]
    [InlineData(3, "Ryker's Hope")]
    public void Pullulanta_ExplicitNamedIncludedRegions_AreEligible(
        int regionId,
        string regionName)
    {
        ExobiologyOccurrenceMatch match =
            Match(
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
    [InlineData(180.0)]
    [InlineData(195.0)]
    public void Pullulanta_RepresentedTemperatureBoundaries_AreEligible(
        double temperatureK)
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Region(
                    30,
                    "Perseus Arm"),
                temperatureK:
                    temperatureK);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);
    }


    [Fact]
    public void Pullulanta_CanonnUpperObservation_RemainsIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Region(
                    30,
                    "Perseus Arm"),
                temperatureK:
                    195.39);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Pullulanta_BioScanUpperBoundary_RemainsIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Region(
                    30,
                    "Perseus Arm"),
                temperatureK:
                    197.0);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Pullulanta_CarbonDioxideRichBreadth_IsNotPromoted()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Region(
                    30,
                    "Perseus Arm"),
                atmosphereType:
                    "CarbonDioxideRich");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Pullulanta_OtherKnownRegion_IsUnsupportedNotDisproven()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Region(
                    18,
                    "Inner Orion Spur"));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);

        Assert.Equal(
            ExobiologyOccurrenceCoverage.Partial,
            match.Rule.Coverage);
    }


    [Fact]
    public void Pullulanta_AtPointTwoSevenG_RemainsIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Region(
                    30,
                    "Perseus Arm"),
                gravityG:
                    0.27);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Pullulanta_MissingRegionKnowledge_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                region:
                    null);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            "GalacticRegion",
            match.MissingFacts);
    }


    [Fact]
    public void Pullulanta_MissingTemperatureKnowledge_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Region(
                    30,
                    "Perseus Arm"),
                temperatureK:
                    null);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            "SurfaceTemperature",
            match.MissingFacts);
    }


    private static ExobiologyOccurrenceRule Rule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                    "Cactoida Pullulanta");
    }


    private static ExobiologyOccurrenceMatch Match(
        GalacticRegion? region,
        string planetClass = "Rocky body",
        string? atmosphereType = "CarbonDioxide",
        double? temperatureK = 187.0,
        double? gravityG = 0.20)
    {
        BodyEnvironmentFacts body =
            new BodyEnvironmentFacts(
                Key:
                    new BodyEnvironmentKey(
                        TestSystemAddress,
                        4),
                BodyName:
                    "CODEX-04 Cactoida Pullulanta synthetic body",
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
                    string.Empty,
                SurfaceTemperature:
                    temperatureK,
                SurfaceGravity:
                    gravityG.HasValue
                        ? gravityG.Value *
                            StandardGravityMetersPerSecondSquared
                        : null,
                SurfacePressure:
                    5_000.0,
                Landable:
                    true,
                MassEM:
                    0.01,
                Radius:
                    1_000_000.0,
                LatestObservedAtUtc:
                    DateTimeOffset.Parse(
                        "2026-08-19T01:45:00Z"));


        var context =
            new ExobiologyOccurrenceContext(
                Body:
                    body,
                GalacticRegion:
                    region);


        return Assert.Single(
            ExobiologyOccurrenceCatalogue.Evaluate(
                context,
                ExobiologyGenus.Cactoida),
            match =>
                match.Rule.SpeciesName ==
                    "Cactoida Pullulanta");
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