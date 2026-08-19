using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class FrutexaCollumOccurrenceRulesTests
{
    private const long TestSystemAddress =
        990000000707;

    private const double StandardGravityMetersPerSecondSquared =
        9.80665;


    [Fact]
    public void Collum_CarriesConservativeSpecialistRockyPartialPath()
    {
        ExobiologyOccurrenceRule rule =
            Rule();


        Assert.Equal(
            "$Codex_Ent_Shrubs_07",
            rule.SpeciesId);

        Assert.Equal(
            "Frutexa Collum",
            rule.SpeciesName);

        Assert.Equal(
            ExobiologyGenus.Frutexa,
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
                "SulphurDioxide"
            },
            path.AtmosphereTypes);

        Assert.Equal(
            new[]
            {
                "Rocky body"
            },
            path.PlanetClasses);


        Assert.Null(
            path.SurfaceTemperatureK);

        Assert.Null(
            path.SurfacePressurePa);


        ExobiologyNumericConstraint gravity =
            Assert.IsType<ExobiologyNumericConstraint>(
                path.SurfaceGravityG);

        Assert.Null(
            gravity.Minimum);

        Assert.Equal(
            0.27,
            gravity.Maximum);

        Assert.True(
            gravity.MaximumInclusive);


        Assert.Empty(
            path.GalacticRegionIds);

        Assert.Empty(
            path.ExcludedGalacticRegionIds);

        Assert.Null(
            path.RequiredSystemAddress);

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
            "90%",
            provenance);

        Assert.Contains(
            "10%",
            provenance);

        Assert.Contains(
            "132",
            provenance);

        Assert.Contains(
            "210.31",
            provenance);

        Assert.Contains(
            "0.28 g",
            provenance);

        Assert.Contains(
            "0.276 g",
            provenance);

        Assert.Contains(
            "High Metal Content",
            provenance);

        Assert.Contains(
            "not promoted",
            provenance);


        ExobiologyValueEntry value =
            Assert.IsType<ExobiologyValueEntry>(
                ExobiologyValueCatalogue.Find(
                    rule.SpeciesId));

        Assert.Equal(
            "Frutexa Collum",
            value.SpeciesName);

        Assert.Equal(
            1_639_800,
            value.BaseValue);


        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Frutexa));
    }


    [Fact]
    public void Collum_MidBandRockySulphurDioxide_IsEligible()
    {
        AssertEligible(
            Match(
                Body()));
    }


    [Fact]
    public void Collum_AtPointTwoSevenG_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    gravityG:
                        0.27)));
    }


    [Fact]
    public void Collum_AbovePointTwoSevenG_RemainsIndeterminate()
    {
        AssertUnsupported(
            Match(
                Body(
                    gravityG:
                        0.270001)));
    }


    [Fact]
    public void Collum_NoMinimumGravity_IsRepresented()
    {
        AssertEligible(
            Match(
                Body(
                    gravityG:
                        0.001)));
    }


    [Fact]
    public void Collum_HighMetalContent_RemainsUnrepresentedBreadth()
    {
        AssertUnsupported(
            Match(
                Body(
                    planetClass:
                        "High metal content body")));
    }


    [Fact]
    public void Collum_BioScanHmcEmpiricalEnvelope_IsStillNotPromoted()
    {
        AssertUnsupported(
            Match(
                Body(
                    planetClass:
                        "High metal content body",
                    temperatureK:
                        133.0,
                    gravityG:
                        0.27,
                    pressurePa:
                        405.3,
                    volcanism:
                        "")));
    }


    [Fact]
    public void Collum_CarbonDioxideAtmosphere_RemainsIndeterminate()
    {
        AssertUnsupported(
            Match(
                Body(
                    atmosphereType:
                        "CarbonDioxide")));
    }


    [Fact]
    public void Collum_IcyBody_RemainsIndeterminate()
    {
        AssertUnsupported(
            Match(
                Body(
                    planetClass:
                        "Icy body")));
    }


    [Fact]
    public void Collum_MissingAtmosphereKnowledge_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    atmosphereType:
                        null));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.AtmosphereType),
            match.MissingFacts);
    }


    [Fact]
    public void Collum_EmptyPlanetClassKnowledge_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    planetClass:
                        string.Empty));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.PlanetClass),
            match.MissingFacts);
    }


    [Fact]
    public void Collum_MissingGravityKnowledge_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    gravityG:
                        null));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.SurfaceGravity),
            match.MissingFacts);
    }


    [Fact]
    public void Collum_MissingTemperatureKnowledge_DoesNotInventRequirement()
    {
        AssertEligible(
            Match(
                Body(
                    temperatureK:
                        null)));
    }


    [Fact]
    public void Collum_LowTemperature_IsNotRejectedByEmpiricalMinimum()
    {
        AssertEligible(
            Match(
                Body(
                    temperatureK:
                        50.0)));
    }


    [Fact]
    public void Collum_HighTemperature_IsNotRejectedByEmpiricalMaximum()
    {
        AssertEligible(
            Match(
                Body(
                    temperatureK:
                        300.0)));
    }


    [Fact]
    public void Collum_MissingPressureKnowledge_DoesNotInventRequirement()
    {
        AssertEligible(
            Match(
                Body(
                    pressurePa:
                        null)));
    }


    [Fact]
    public void Collum_Volcanism_IsNotMadeMandatory()
    {
        AssertEligible(
            Match(
                Body(
                    volcanism:
                        "Major Water Geysers")));
    }


    [Fact]
    public void Collum_InnerOrionSpur_IsEligibleWithoutRegionalRequirement()
    {
        AssertEligible(
            Match(
                Body(),
                Region(
                    18,
                    "Inner Orion Spur")));
    }


    [Fact]
    public void Collum_GalacticCentre_IsEligibleWithoutRegionalRequirement()
    {
        AssertEligible(
            Match(
                Body(),
                Region(
                    1,
                    "Galactic Centre")));
    }


    [Fact]
    public void Collum_MissingRegionKnowledge_DoesNotBlockRegionFreePath()
    {
        AssertEligible(
            Match(
                Body()));
    }


    private static ExobiologyOccurrenceRule Rule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                    "Frutexa Collum");
    }


    private static void AssertEligible(
        ExobiologyOccurrenceMatch match)
    {
        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    private static void AssertUnsupported(
        ExobiologyOccurrenceMatch match)
    {
        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);

        Assert.Equal(
            ExobiologyOccurrenceCoverage.Partial,
            match.Rule.Coverage);
    }


    private static ExobiologyOccurrenceMatch Match(
        BodyEnvironmentFacts body,
        GalacticRegion? region = null)
    {
        var context =
            new ExobiologyOccurrenceContext(
                Body:
                    body,
                GalacticRegion:
                    region);


        return Assert.Single(
            ExobiologyOccurrenceCatalogue.Evaluate(
                context,
                ExobiologyGenus.Frutexa),
            match =>
                match.Rule.SpeciesName ==
                    "Frutexa Collum");
    }


    private static GalacticRegion Region(
        int regionId,
        string regionName,
        long systemAddress = TestSystemAddress)
    {
        return new GalacticRegion(
            SystemAddress:
                systemAddress,
            RegionId:
                regionId,
            RegionName:
                regionName);
    }


    private static BodyEnvironmentFacts Body(
        long systemAddress = TestSystemAddress,
        int bodyId = 1,
        string bodyName = "CODEX-04 Frutexa Collum synthetic body",
        string planetClass = "Rocky body",
        string? atmosphereType = "SulphurDioxide",
        double? temperatureK = 175.0,
        double? gravityG = 0.10,
        double? pressurePa = 1_000.0,
        string? volcanism = "")
    {
        return new BodyEnvironmentFacts(
            Key:
                new BodyEnvironmentKey(
                    systemAddress,
                    bodyId),
            BodyName:
                bodyName,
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
                pressurePa,
            Landable:
                true,
            MassEM:
                0.05,
            Radius:
                2_000_000.0,
            LatestObservedAtUtc:
                DateTimeOffset.Parse(
                    "2026-08-19T23:10:00Z"));
    }
}
