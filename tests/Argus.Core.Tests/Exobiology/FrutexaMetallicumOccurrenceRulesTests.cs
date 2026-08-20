using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class FrutexaMetallicumOccurrenceRulesTests
{
    private const long TestSystemAddress =
        990000000703;

    private const double StandardGravityMetersPerSecondSquared =
        9.80665;


    [Fact]
    public void Metallicum_CarriesExactlyTwoApprovedSpecialistPartialPaths()
    {
        ExobiologyOccurrenceRule rule =
            Rule();


        Assert.Equal(
            "$Codex_Ent_Shrubs_03",
            rule.SpeciesId);

        Assert.Equal(
            "Frutexa Metallicum",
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

        Assert.Equal(
            2,
            paths.Count);


        ExobiologyOccurrenceConditionSet ammonia =
            Path(
                rule,
                "Ammonia");

        ExobiologyOccurrenceConditionSet carbonDioxide =
            Path(
                rule,
                "CarbonDioxide");


        AssertCommonPath(
            ammonia,
            "Ammonia");

        Assert.Null(
            ammonia.SurfaceTemperatureK);

        string ammoniaProvenance =
            Assert.IsType<string>(
                ammonia.ProvenanceNotes);

        Assert.DoesNotContain(
            "197 K",
            ammoniaProvenance);


        AssertCommonPath(
            carbonDioxide,
            "CarbonDioxide");

        string carbonDioxideProvenance =
            Assert.IsType<string>(
                carbonDioxide.ProvenanceNotes);

        Assert.Contains(
            "197 K",
            carbonDioxideProvenance);

        ExobiologyNumericConstraint temperature =
            Assert.IsType<ExobiologyNumericConstraint>(
                carbonDioxide.SurfaceTemperatureK);

        Assert.Null(
            temperature.Minimum);

        Assert.Equal(
            195.0,
            temperature.Maximum);

        Assert.False(
            temperature.MaximumInclusive);


        foreach (
            ExobiologyOccurrenceConditionSet path
            in paths)
        {
            Assert.Null(
                path.SurfacePressurePa);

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
                "0.276 g",
                provenance);

            Assert.Contains(
                "0.28 g",
                provenance);

            Assert.Contains(
                "Methane",
                provenance);

            Assert.Contains(
                "Water",
                provenance);

            Assert.Contains(
                "105 Frontier journals",
                provenance);

            Assert.Contains(
                "superseded",
                provenance);
        }


        ExobiologyValueEntry value =
            Assert.IsType<ExobiologyValueEntry>(
                ExobiologyValueCatalogue.Find(
                    rule.SpeciesId));

        Assert.Equal(
            "Frutexa Metallicum",
            value.SpeciesName);

        Assert.Equal(
            1_632_500,
            value.BaseValue);


        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Frutexa));
    }


    [Fact]
    public void Metallicum_OrdinaryAmmoniaHmcBody_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    atmosphereType:
                        "Ammonia")));
    }


    [Fact]
    public void Metallicum_CarbonDioxideBelow195K_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    atmosphereType:
                        "CarbonDioxide",
                    temperatureK:
                        194.999)));
    }


    [Fact]
    public void Metallicum_CarbonDioxideAt195K_RemainsIndeterminate()
    {
        AssertUnsupported(
            Match(
                Body(
                    atmosphereType:
                        "CarbonDioxide",
                    temperatureK:
                        195.0)));
    }


    [Fact]
    public void Metallicum_BioScan197K_IsNotPromotedAsCarbonDioxideCeiling()
    {
        AssertUnsupported(
            Match(
                Body(
                    atmosphereType:
                        "CarbonDioxide",
                    temperatureK:
                        197.0)));
    }


    [Fact]
    public void Metallicum_AmmoniaAt195K_IsStillEligible()
    {
        AssertEligible(
            Match(
                Body(
                    atmosphereType:
                        "Ammonia",
                    temperatureK:
                        195.0)));
    }


    [Fact]
    public void Metallicum_AmmoniaHighTemperature_IsNotGivenInventedCeiling()
    {
        AssertEligible(
            Match(
                Body(
                    atmosphereType:
                        "Ammonia",
                    temperatureK:
                        400.0)));
    }


    [Fact]
    public void Metallicum_AmmoniaAtPointTwoSevenG_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    atmosphereType:
                        "Ammonia",
                    gravityG:
                        0.27)));
    }


    [Fact]
    public void Metallicum_CarbonDioxideAtPointTwoSevenG_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    atmosphereType:
                        "CarbonDioxide",
                    temperatureK:
                        170.0,
                    gravityG:
                        0.27)));
    }


    [Fact]
    public void Metallicum_AbovePointTwoSevenG_RemainsIndeterminate()
    {
        AssertUnsupported(
            Match(
                Body(
                    atmosphereType:
                        "Ammonia",
                    gravityG:
                        0.270001)));
    }


    [Fact]
    public void Metallicum_BioScanPointTwoSevenSixG_IsNotPromotedAsCeiling()
    {
        AssertUnsupported(
            Match(
                Body(
                    atmosphereType:
                        "CarbonDioxide",
                    temperatureK:
                        170.0,
                    gravityG:
                        0.276)));
    }


    [Fact]
    public void Metallicum_NoMinimumGravity_IsInvented()
    {
        AssertEligible(
            Match(
                Body(
                    atmosphereType:
                        "Ammonia",
                    gravityG:
                        0.01)));
    }


    [Fact]
    public void Metallicum_MissingGravityKnowledge_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    atmosphereType:
                        "Ammonia",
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
    public void Metallicum_MissingAtmosphereKnowledge_IsExplicitlyIndeterminate()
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
    public void Metallicum_EmptyPlanetClassKnowledge_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    planetClass:
                        string.Empty,
                    atmosphereType:
                        "Ammonia"));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.PlanetClass),
            match.MissingFacts);
    }


    [Fact]
    public void Metallicum_MissingTemperatureKnowledge_DoesNotBlockAmmonia()
    {
        AssertEligible(
            Match(
                Body(
                    atmosphereType:
                        "Ammonia",
                    temperatureK:
                        null)));
    }


    [Fact]
    public void Metallicum_MissingTemperatureKnowledge_BlocksOnlyCarbonDioxidePath()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    atmosphereType:
                        "CarbonDioxide",
                    temperatureK:
                        null));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.SurfaceTemperature),
            match.MissingFacts);
    }


    [Fact]
    public void Metallicum_MissingPressureKnowledge_DoesNotBlockPath()
    {
        AssertEligible(
            Match(
                Body(
                    atmosphereType:
                        "CarbonDioxide",
                    temperatureK:
                        170.0,
                    pressurePa:
                        null)));
    }


    [Fact]
    public void Metallicum_NoVolcanism_IsCompatibleWithoutBecomingMandatory()
    {
        AssertEligible(
            Match(
                Body(
                    atmosphereType:
                        "Ammonia",
                    volcanism:
                        "")));
    }


    [Fact]
    public void Metallicum_UnrelatedVolcanism_IsNotInventedAsExclusion()
    {
        AssertEligible(
            Match(
                Body(
                    atmosphereType:
                        "CarbonDioxide",
                    temperatureK:
                        170.0,
                    volcanism:
                        "Major Silicate Vapour Geysers")));
    }


    [Fact]
    public void Metallicum_Methane_RemainsOutsideRepresentedPartialKnowledge()
    {
        AssertUnsupported(
            Match(
                Body(
                    atmosphereType:
                        "Methane")));
    }


    [Fact]
    public void Metallicum_Water_RemainsOutsideRepresentedPartialKnowledge()
    {
        AssertUnsupported(
            Match(
                Body(
                    atmosphereType:
                        "Water")));
    }


    [Fact]
    public void Metallicum_RockyBody_RemainsOutsideRepresentedPartialKnowledge()
    {
        AssertUnsupported(
            Match(
                Body(
                    planetClass:
                        "Rocky body",
                    atmosphereType:
                        "Ammonia")));
    }


    [Fact]
    public void Metallicum_RegionKnowledge_IsNotRequiredByEitherPath()
    {
        AssertEligible(
            Match(
                Body(
                    atmosphereType:
                        "Ammonia")));

        AssertEligible(
            Match(
                Body(
                    atmosphereType:
                        "Ammonia"),
                Region(
                    30,
                    "Perseus Arm")));

        AssertEligible(
            Match(
                Body(
                    atmosphereType:
                        "CarbonDioxide",
                    temperatureK:
                        170.0)));

        AssertEligible(
            Match(
                Body(
                    atmosphereType:
                        "CarbonDioxide",
                    temperatureK:
                        170.0),
                Region(
                    1,
                    "Galactic Centre")));
    }


    private static void AssertCommonPath(
        ExobiologyOccurrenceConditionSet path,
        string atmosphere)
    {
        IReadOnlyList<string> atmospheres =
            Assert.IsAssignableFrom<IReadOnlyList<string>>(
                path.AtmosphereTypes);

        Assert.Equal(
            new[]
            {
                atmosphere
            },
            atmospheres);


        IReadOnlyList<string> planetClasses =
            Assert.IsAssignableFrom<IReadOnlyList<string>>(
                path.PlanetClasses);

        Assert.Equal(
            new[]
            {
                "High metal content body"
            },
            planetClasses);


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
    }


    private static ExobiologyOccurrenceConditionSet Path(
        ExobiologyOccurrenceRule rule,
        string atmosphere)
    {
        IReadOnlyList<ExobiologyOccurrenceConditionSet> paths =
            Assert.IsAssignableFrom<
                IReadOnlyList<ExobiologyOccurrenceConditionSet>>(
                    rule.ConditionSets);


        return Assert.Single(
            paths,
            path =>
                path.AtmosphereTypes?.Contains(
                    atmosphere) == true);
    }


    private static ExobiologyOccurrenceRule Rule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                    "Frutexa Metallicum");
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
                    "Frutexa Metallicum");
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
        string bodyName = "CODEX-04 Frutexa Metallicum synthetic body",
        string planetClass = "High metal content body",
        string? atmosphereType = "Ammonia",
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
                    "2026-08-20T13:44:23Z"));
    }
}
