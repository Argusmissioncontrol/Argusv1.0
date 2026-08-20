using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class FrutexaSponsaeOccurrenceRulesTests
{
    private const long TestSystemAddress =
        990000000706;

    private const double StandardGravityMetersPerSecondSquared =
        9.80665;


    [Fact]
    public void Sponsae_CarriesConservativeSpecialistRockyWaterPartialPath()
    {
        ExobiologyOccurrenceRule rule =
            Rule();


        Assert.Equal(
            "$Codex_Ent_Shrubs_06",
            rule.SpeciesId);

        Assert.Equal(
            "Frutexa Sponsae",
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
                "Water"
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


        Assert.Equal(
            ExobiologyVolcanismRequirement.Unspecified,
            path.VolcanismRequirement);

        Assert.Empty(
            path.GalacticRegionIds);

        Assert.Empty(
            path.ExcludedGalacticRegionIds);

        Assert.Null(
            path.RequiredSystemAddress);


        Assert.Equal(
            "Deep Space Network + Canonn Research + EDMC-BioScan",
            path.ProvenanceSource);


        string provenance =
            Assert.IsType<string>(
                path.ProvenanceNotes);


        Assert.Contains(
            "0.27 g",
            provenance);

        Assert.Contains(
            "0.056 g",
            provenance);

        Assert.Contains(
            "Insignificant",
            provenance);

        Assert.Contains(
            "water-family",
            provenance);

        Assert.Contains(
            "105",
            provenance);

        Assert.Contains(
            "not promoted",
            provenance);


        ExobiologyValueEntry value =
            Assert.IsType<ExobiologyValueEntry>(
                ExobiologyValueCatalogue.Find(
                    rule.SpeciesId));

        Assert.Equal(
            "Frutexa Sponsae",
            value.SpeciesName);

        Assert.Equal(
            5_988_000,
            value.BaseValue);


        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Frutexa));
    }


    [Fact]
    public void Sponsae_OrdinaryRockyWaterBody_IsEligible()
    {
        AssertEligible(
            Match(
                Body()));
    }


    [Fact]
    public void Sponsae_AtPointTwoSevenG_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    gravityG:
                        0.27)));
    }


    [Fact]
    public void Sponsae_AbovePointTwoSevenG_RemainsIndeterminate()
    {
        AssertUnsupported(
            Match(
                Body(
                    gravityG:
                        0.270001)));
    }


    [Fact]
    public void Sponsae_BioScanPointZeroFiveSixG_IsNotMadeTheCeiling()
    {
        AssertEligible(
            Match(
                Body(
                    gravityG:
                        0.056)));
    }


    [Fact]
    public void Sponsae_CanonnObservedPointZeroSixG_IsStillEligible()
    {
        AssertEligible(
            Match(
                Body(
                    gravityG:
                        0.06)));
    }


    [Fact]
    public void Sponsae_NoMinimumGravity_IsInvented()
    {
        AssertEligible(
            Match(
                Body(
                    gravityG:
                        0.01)));
    }


    [Fact]
    public void Sponsae_HighMetalContent_RemainsOutsideRepresentedPartialPath()
    {
        AssertUnsupported(
            Match(
                Body(
                    planetClass:
                        "High metal content body")));
    }


    [Fact]
    public void Sponsae_CarbonDioxide_RemainsOutsideRepresentedPartialPath()
    {
        AssertUnsupported(
            Match(
                Body(
                    atmosphereType:
                        "CarbonDioxide")));
    }


    [Fact]
    public void Sponsae_MissingAtmosphereKnowledge_IsExplicitlyIndeterminate()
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
    public void Sponsae_EmptyPlanetClassKnowledge_IsExplicitlyIndeterminate()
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
    public void Sponsae_MissingGravityKnowledge_IsExplicitlyIndeterminate()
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
    public void Sponsae_MissingTemperatureKnowledge_DoesNotBlockPath()
    {
        AssertEligible(
            Match(
                Body(
                    temperatureK:
                        null)));
    }


    [Fact]
    public void Sponsae_LowTemperature_IsNotRejectedByObservedCanonnRange()
    {
        AssertEligible(
            Match(
                Body(
                    temperatureK:
                        100.0)));
    }


    [Fact]
    public void Sponsae_HighTemperature_IsNotRejectedByObservedCanonnRange()
    {
        AssertEligible(
            Match(
                Body(
                    temperatureK:
                        600.0)));
    }


    [Fact]
    public void Sponsae_MissingPressureKnowledge_DoesNotBlockPath()
    {
        AssertEligible(
            Match(
                Body(
                    pressurePa:
                        null)));
    }


    [Fact]
    public void Sponsae_NoVolcanism_IsCompatibleWithoutBecomingMandatory()
    {
        AssertEligible(
            Match(
                Body(
                    volcanism:
                        "")));
    }


    [Fact]
    public void Sponsae_WaterVolcanism_IsCompatibleWithoutBecomingMandatory()
    {
        AssertEligible(
            Match(
                Body(
                    volcanism:
                        "Minor Water Geysers")));
    }


    [Fact]
    public void Sponsae_UnrelatedVolcanism_IsNotInventedAsExclusion()
    {
        AssertEligible(
            Match(
                Body(
                    volcanism:
                        "Major Silicate Vapour Geysers")));
    }


    [Fact]
    public void Sponsae_RegionKnowledge_IsNotRequired()
    {
        AssertEligible(
            Match(
                Body()));

        AssertEligible(
            Match(
                Body(),
                Region(
                    30,
                    "Perseus Arm")));
    }


    private static ExobiologyOccurrenceRule Rule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                    "Frutexa Sponsae");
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
                    "Frutexa Sponsae");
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
        string bodyName = "CODEX-04 Frutexa Sponsae synthetic body",
        string planetClass = "Rocky body",
        string? atmosphereType = "Water",
        double? temperatureK = 425.0,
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
                    "2026-08-20T13:07:06Z"));
    }
}
