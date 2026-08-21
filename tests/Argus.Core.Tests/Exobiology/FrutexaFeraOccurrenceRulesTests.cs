using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class FrutexaFeraOccurrenceRulesTests
{
    private const long TestSystemAddress =
        990000000705;

    private const double StandardGravityMetersPerSecondSquared =
        9.80665;


    [Fact]
    public void Fera_CarriesExactlyOneApprovedSpecialistPartialPath()
    {
        ExobiologyOccurrenceRule rule =
            Rule();

        Assert.Equal(
            "$Codex_Ent_Shrubs_05",
            rule.SpeciesId);

        Assert.Equal(
            "Frutexa Fera",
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


        ExobiologyValueEntry value =
            Assert.IsType<ExobiologyValueEntry>(
                ExobiologyValueCatalogue.Find(
                    "$Codex_Ent_Shrubs_05"));

        Assert.Equal(
            "Frutexa Fera",
            value.SpeciesName);

        Assert.Equal(
            1_632_500,
            value.BaseValue);

        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Frutexa));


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

        Assert.Null(
            temperature.Minimum);

        Assert.Equal(
            195.0,
            temperature.Maximum);

        Assert.False(
            temperature.MaximumInclusive);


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


        Assert.Equal(
            new[]
            {
                1,
                2,
                27
            },
            path.GalacticRegionIds);

        Assert.Empty(
            path.ExcludedGalacticRegionIds);

        Assert.Null(
            path.SurfacePressurePa);

        Assert.Equal(
            ExobiologyVolcanismRequirement.Unspecified,
            path.VolcanismRequirement);

        Assert.Null(
            path.RequiredSystemAddress);


        Assert.Equal(
            "Deep Space Network + Canonn Research + EDMC-BioScan",
            path.ProvenanceSource);

        string provenance =
            Assert.IsType<string>(
                path.ProvenanceNotes);

        Assert.Contains(
            "195 K",
            provenance);

        Assert.Contains(
            "195.38",
            provenance);

        Assert.Contains(
            "197 K",
            provenance);

        Assert.Contains(
            "0.27 g",
            provenance);

        Assert.Contains(
            "0.276 g",
            provenance);

        Assert.Contains(
            "Outer Arm",
            provenance);

        Assert.Contains(
            "Empyrean Straits",
            provenance);

        Assert.Contains(
            "Galactic Centre",
            provenance);

        Assert.Contains(
            "105 Frontier journals",
            provenance);
    }


    [Theory]
    [InlineData(1, "Galactic Centre")]
    [InlineData(2, "Empyrean Straits")]
    [InlineData(27, "Outer Arm")]
    public void Fera_ApprovedPositiveRegionsAreEligible(
        int regionId,
        string regionName)
    {
        AssertEligible(
            Match(
                Body(),
                Region(
                    regionId,
                    regionName)));
    }


    [Fact]
    public void Fera_KnownOutsideRegion_RemainsPartialIndeterminate()
    {
        AssertUnsupported(
            Match(
                Body(),
                Region(
                    30,
                    "Perseus Arm")));
    }


    [Fact]
    public void Fera_MissingRegionKnowledge_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(),
                region:
                    null);

        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            "GalacticRegion",
            match.MissingFacts);
    }


    [Theory]
    [InlineData(195.0)]
    [InlineData(195.38)]
    [InlineData(197.0)]
    public void Fera_AtOrAboveMaintainedTemperatureBoundary_RemainsPartialIndeterminate(
        double temperatureK)
    {
        AssertUnsupported(
            Match(
                Body(
                    temperatureK:
                        temperatureK),
                Region(
                    27,
                    "Outer Arm")));
    }


    [Fact]
    public void Fera_NoMinimumTemperature_IsInvented()
    {
        AssertEligible(
            Match(
                Body(
                    temperatureK:
                        100.0),
                Region(
                    27,
                    "Outer Arm")));
    }


    [Fact]
    public void Fera_MissingTemperatureKnowledge_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    temperatureK:
                        null),
                Region(
                    27,
                    "Outer Arm"));

        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.SurfaceTemperature),
            match.MissingFacts);
    }


    [Fact]
    public void Fera_AtPointTwoSevenG_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    gravityG:
                        0.27),
                Region(
                    27,
                    "Outer Arm")));
    }


    [Theory]
    [InlineData(0.270001)]
    [InlineData(0.276)]
    public void Fera_AboveMaintainedGravityCeiling_RemainsPartialIndeterminate(
        double gravityG)
    {
        AssertUnsupported(
            Match(
                Body(
                    gravityG:
                        gravityG),
                Region(
                    27,
                    "Outer Arm")));
    }


    [Fact]
    public void Fera_NoMinimumGravity_IsInvented()
    {
        AssertEligible(
            Match(
                Body(
                    gravityG:
                        0.01),
                Region(
                    27,
                    "Outer Arm")));
    }


    [Fact]
    public void Fera_MissingGravityKnowledge_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    gravityG:
                        null),
                Region(
                    27,
                    "Outer Arm"));

        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.SurfaceGravity),
            match.MissingFacts);
    }


    [Fact]
    public void Fera_Ammonia_RemainsOutsideRepresentedPartialKnowledge()
    {
        AssertUnsupported(
            Match(
                Body(
                    atmosphereType:
                        "Ammonia"),
                Region(
                    27,
                    "Outer Arm")));
    }


    [Fact]
    public void Fera_MissingAtmosphereKnowledge_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    atmosphereType:
                        null),
                Region(
                    27,
                    "Outer Arm"));

        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.AtmosphereType),
            match.MissingFacts);
    }


    [Fact]
    public void Fera_HighMetalContent_RemainsOutsideRepresentedPartialKnowledge()
    {
        AssertUnsupported(
            Match(
                Body(
                    planetClass:
                        "High metal content body"),
                Region(
                    27,
                    "Outer Arm")));
    }


    [Fact]
    public void Fera_EmptyPlanetClassKnowledge_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    planetClass:
                        string.Empty),
                Region(
                    27,
                    "Outer Arm"));

        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.PlanetClass),
            match.MissingFacts);
    }


    [Fact]
    public void Fera_MissingPressureKnowledge_DoesNotBlockPath()
    {
        AssertEligible(
            Match(
                Body(
                    pressurePa:
                        null),
                Region(
                    27,
                    "Outer Arm")));
    }


    [Fact]
    public void Fera_NoVolcanism_IsCompatibleWithoutBecomingMandatory()
    {
        AssertEligible(
            Match(
                Body(
                    volcanism:
                        ""),
                Region(
                    27,
                    "Outer Arm")));
    }


    [Fact]
    public void Fera_UnrelatedVolcanism_IsNotInventedAsExclusion()
    {
        AssertEligible(
            Match(
                Body(
                    volcanism:
                        "Major Silicate Vapour Geysers"),
                Region(
                    27,
                    "Outer Arm")));
    }


    [Fact]
    public void Fera_RegionMatchingUsesCanonicalIdNotDisplayName()
    {
        AssertEligible(
            Match(
                Body(),
                Region(
                    27,
                    "Definitely Not The Canonical Display Name")));
    }


    private static ExobiologyOccurrenceRule Rule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                    "Frutexa Fera");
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
        GalacticRegion? region)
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
                    "Frutexa Fera");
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
        string bodyName = "CODEX-04 Frutexa Fera synthetic body",
        string planetClass = "Rocky body",
        string? atmosphereType = "CarbonDioxide",
        double? temperatureK = 170.0,
        double? gravityG = 0.10,
        double? pressurePa = 5_000.0,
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
                    "2026-08-21T00:00:00Z"));
    }
}