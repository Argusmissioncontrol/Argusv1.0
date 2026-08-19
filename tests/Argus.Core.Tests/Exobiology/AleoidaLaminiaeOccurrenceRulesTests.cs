using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class AleoidaLaminiaeOccurrenceRulesTests
{
    private const long TestSystemAddress =
        990000000104;

    private const double StandardGravityMetersPerSecondSquared =
        9.80665;


    [Fact]
    public void Laminiae_CarriesReconciledPartialRegionalPath()
    {
        ExobiologyOccurrenceRule rule =
            Rule();


        Assert.Equal(
            "$Codex_Ent_Aleoids_04",
            rule.SpeciesId);

        Assert.Equal(
            "Aleoida Laminiae",
            rule.SpeciesName);

        Assert.Equal(
            ExobiologyGenus.Aleoida,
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
                "Ammonia"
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
            152.0,
            temperature.Minimum);

        Assert.True(
            temperature.MinimumInclusive);

        Assert.Equal(
            177.0,
            temperature.Maximum);

        Assert.True(
            temperature.MaximumInclusive);


        ExobiologyNumericConstraint gravity =
            Assert.IsType<ExobiologyNumericConstraint>(
                path.SurfaceGravityG);

        Assert.Null(
            gravity.Minimum);

        Assert.Equal(
            0.27,
            gravity.Maximum);

        Assert.False(
            gravity.MaximumInclusive);


        Assert.Equal(
            new[]
            {
                1,
                4,
                16,
                21
            },
            path.GalacticRegionIds);


        Assert.Equal(
            "Canonn Research + EDMC-BioScan + Deep Space Network",
            path.ProvenanceSource);


        string notes =
            Assert.IsType<string>(
                path.ProvenanceNotes);

        Assert.Contains(
            "0.28 g",
            notes);

        Assert.Contains(
            "0.276 g",
            notes);

        Assert.Contains(
            "not normalized",
            notes);


        ExobiologyValueEntry value =
            Assert.IsType<ExobiologyValueEntry>(
                ExobiologyValueCatalogue.Find(
                    rule.SpeciesId));

        Assert.Equal(
            "Aleoida Laminiae",
            value.SpeciesName);

        Assert.Equal(
            3_385_200,
            value.BaseValue);


        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Aleoida));
    }


    [Fact]
    public void Laminiae_RockyOrionCygnusPath_IsEligible()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Region(
                    16,
                    "Orion-Cygnus Arm"),
                planetClass:
                    "Rocky body");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Laminiae_HighMetalContentSagittariusCarinaPath_IsEligible()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Region(
                    21,
                    "Sagittarius-Carina Arm"),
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
    [InlineData(4, "Odin's Hold")]
    public void Laminiae_ExplicitNamedIncludedRegions_AreEligible(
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
    [InlineData(152.0)]
    [InlineData(177.0)]
    public void Laminiae_RepresentedTemperatureBoundaries_AreEligible(
        double temperatureK)
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Region(
                    16,
                    "Orion-Cygnus Arm"),
                temperatureK:
                    temperatureK);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);
    }


    [Fact]
    public void Laminiae_AboveRepresentedTemperatureBand_RemainsIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Region(
                    16,
                    "Orion-Cygnus Arm"),
                temperatureK:
                    177.01);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Laminiae_OtherKnownRegion_IsUnsupportedNotDisproven()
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
    public void Laminiae_AtPointTwoSevenG_RemainsIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Region(
                    16,
                    "Orion-Cygnus Arm"),
                gravityG:
                    0.27);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Laminiae_MissingRegionKnowledge_IsExplicitlyIndeterminate()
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
    public void Laminiae_NonAmmoniaAtmosphere_IsNotSilentlyInvented()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Region(
                    16,
                    "Orion-Cygnus Arm"),
                atmosphereType:
                    "CarbonDioxide");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    private static ExobiologyOccurrenceRule Rule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                    "Aleoida Laminiae");
    }


    private static ExobiologyOccurrenceMatch Match(
        GalacticRegion? region,
        string planetClass = "Rocky body",
        string? atmosphereType = "Ammonia",
        double? temperatureK = 165.0,
        double? gravityG = 0.20)
    {
        BodyEnvironmentFacts body =
            new BodyEnvironmentFacts(
                Key:
                    new BodyEnvironmentKey(
                        TestSystemAddress,
                        4),
                BodyName:
                    "CODEX-04 Aleoida Laminiae synthetic body",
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
                    100.0,
                Landable:
                    true,
                MassEM:
                    0.01,
                Radius:
                    1_000_000.0,
                LatestObservedAtUtc:
                    DateTimeOffset.Parse(
                        "2026-08-19T00:30:00Z"));


        var context =
            new ExobiologyOccurrenceContext(
                Body:
                    body,
                GalacticRegion:
                    region);


        return Assert.Single(
            ExobiologyOccurrenceCatalogue.Evaluate(
                context,
                ExobiologyGenus.Aleoida),
            match =>
                match.Rule.SpeciesName ==
                    "Aleoida Laminiae");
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