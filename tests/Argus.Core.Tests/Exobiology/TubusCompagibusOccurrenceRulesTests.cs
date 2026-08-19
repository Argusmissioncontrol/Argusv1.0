using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class TubusCompagibusOccurrenceRulesTests
{
    private const long TestSystemAddress =
        90000000002;

    private const double StandardGravityMetersPerSecondSquared =
        9.80665;


    [Fact]
    public void Compagibus_CarriesFieldCorroboratedBoundedPartialPath()
    {
        ExobiologyOccurrenceRule rule =
            Rule();


        Assert.Equal(
            "$Codex_Ent_Tubus_05",
            rule.SpeciesId);

        Assert.Equal(
            "Tubus Compagibus",
            rule.SpeciesName);

        Assert.Equal(
            ExobiologyGenus.Tubus,
            rule.Genus);

        Assert.Equal(
            ExobiologyOccurrenceConfidence.FieldCorroborated,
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
                18,
                21
            },
            path.GalacticRegionIds);

        Assert.Empty(
            path.ExcludedGalacticRegionIds);

        Assert.Null(
            path.SurfacePressurePa);

        Assert.Equal(
            ExobiologyVolcanismRequirement.Unspecified,
            path.VolcanismRequirement);


        string provenance =
            Assert.IsType<string>(
                path.ProvenanceNotes);


        Assert.Contains(
            "150.96",
            provenance);

        Assert.Contains(
            "196.74",
            provenance);

        Assert.Contains(
            "197 K",
            provenance);

        Assert.Contains(
            "0.153 g",
            provenance);

        Assert.Contains(
            "0.16 g",
            provenance);

        Assert.Contains(
            "Inner Orion Spur",
            provenance);

        Assert.Contains(
            "HIP 60247 8 a",
            provenance);

        Assert.Contains(
            "Wregoe QH-G c25-8 1 a",
            provenance);

        Assert.Contains(
            "Wregoe NX-E c26-5 1 f",
            provenance);

        Assert.Contains(
            "not promoted",
            provenance);


        ExobiologyValueEntry value =
            Assert.IsType<ExobiologyValueEntry>(
                ExobiologyValueCatalogue.Find(
                    rule.SpeciesId));

        Assert.Equal(
            "Tubus Compagibus",
            value.SpeciesName);

        Assert.Equal(
            7_774_700,
            value.BaseValue);


        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Tubus));
    }


    [Fact]
    public void Compagibus_MidBandSupportedEnvironment_IsEligible()
    {
        AssertEligible(
            Body(
                temperatureK:
                    175.0,
                gravityG:
                    0.10));
    }


    [Fact]
    public void Compagibus_LowerTemperatureBoundary_IsInclusive()
    {
        AssertEligible(
            Body(
                temperatureK:
                    160.0));
    }


    [Fact]
    public void Compagibus_UpperTemperatureBoundary_IsInclusive()
    {
        AssertEligible(
            Body(
                temperatureK:
                    190.0));
    }


    [Fact]
    public void Compagibus_CanonnLowTemperatureObservation_RemainsIndeterminate()
    {
        AssertIndeterminate(
            Body(
                temperatureK:
                    150.96));
    }


    [Fact]
    public void Compagibus_CanonnUpperTemperatureObservation_RemainsIndeterminate()
    {
        AssertIndeterminate(
            Body(
                temperatureK:
                    196.74));
    }


    [Fact]
    public void Compagibus_BioScanUpperTemperatureObservation_RemainsIndeterminate()
    {
        AssertIndeterminate(
            Body(
                temperatureK:
                    197.0));
    }


    [Fact]
    public void Compagibus_AtPointOneFiveG_IsEligible()
    {
        AssertEligible(
            Body(
                gravityG:
                    0.15));
    }


    [Fact]
    public void Compagibus_BioScanPointOneFiveThreeG_RemainsIndeterminate()
    {
        AssertIndeterminate(
            Body(
                gravityG:
                    0.153));
    }


    [Fact]
    public void Compagibus_CanonnPointOneSixG_RemainsIndeterminate()
    {
        AssertIndeterminate(
            Body(
                gravityG:
                    0.16));
    }


    [Theory]
    [InlineData(
        1,
        "Galactic Centre")]
    [InlineData(
        4,
        "Odin's Hold")]
    [InlineData(
        18,
        "Inner Orion Spur")]
    [InlineData(
        21,
        "Sagittarius-Carina Arm")]
    public void Compagibus_SupportedCanonicalRegions_AreEligible(
        int regionId,
        string regionName)
    {
        AssertEligible(
            Body(),
            Region(
                regionId,
                regionName));
    }


    [Fact]
    public void Compagibus_UnrelatedKnownRegion_RemainsIndeterminate()
    {
        AssertIndeterminate(
            Body(),
            Region(
                30,
                "Perseus Arm"));
    }


    [Fact]
    public void Compagibus_CommanderHip60247Body_IsEligibleInInnerOrionSpur()
    {
        const long systemAddress =
            182309701995;


        AssertEligible(
            Body(
                systemAddress:
                    systemAddress,
                bodyId:
                    13,
                bodyName:
                    "HIP 60247 8 a",
                temperatureK:
                    178.259674,
                gravityG:
                    0.049504877),
            Region(
                18,
                "Inner Orion Spur",
                systemAddress));
    }


    [Fact]
    public void Compagibus_CommanderWregoeQhGc258Body_IsEligibleInInnerOrionSpur()
    {
        const long systemAddress =
            2283211657946;


        AssertEligible(
            Body(
                systemAddress:
                    systemAddress,
                bodyId:
                    9,
                bodyName:
                    "Wregoe QH-G c25-8 1 a",
                temperatureK:
                    162.598724,
                gravityG:
                    0.094282043),
            Region(
                18,
                "Inner Orion Spur",
                systemAddress));
    }


    [Fact]
    public void Compagibus_CommanderWregoeNxeC265Body_IsEligibleInInnerOrionSpur()
    {
        const long systemAddress =
            1458376676066;


        AssertEligible(
            Body(
                systemAddress:
                    systemAddress,
                bodyId:
                    15,
                bodyName:
                    "Wregoe NX-E c26-5 1 f",
                temperatureK:
                    165.779816,
                gravityG:
                    0.116184834),
            Region(
                18,
                "Inner Orion Spur",
                systemAddress));
    }


    [Fact]
    public void Compagibus_CarbonDioxideRich_IsNotSilentlyInvented()
    {
        AssertIndeterminate(
            Body(
                atmosphereType:
                    "CarbonDioxideRich"));
    }


    [Fact]
    public void Compagibus_HighMetalContentBody_IsNotSilentlyInvented()
    {
        AssertIndeterminate(
            Body(
                planetClass:
                    "High metal content body"));
    }


    [Fact]
    public void Compagibus_Pressure_IsNotMandatory()
    {
        AssertEligible(
            Body(
                pressurePa:
                    null));
    }


    [Theory]
    [InlineData("")]
    [InlineData("Major Water Geysers")]
    public void Compagibus_Volcanism_IsNotMandatory(
        string volcanism)
    {
        AssertEligible(
            Body(
                volcanism:
                    volcanism));
    }


    [Fact]
    public void Compagibus_MissingAtmosphereKnowledge_IsExplicitlyIndeterminate()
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
    public void Compagibus_MissingTemperatureKnowledge_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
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
    public void Compagibus_MissingGravityKnowledge_IsExplicitlyIndeterminate()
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
    public void Compagibus_MissingRegionKnowledge_IsExplicitlyIndeterminate()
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


    private static ExobiologyOccurrenceRule Rule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                "Tubus Compagibus");
    }


    private static void AssertEligible(
        BodyEnvironmentFacts body)
    {
        AssertEligible(
            body,
            Region(
                18,
                "Inner Orion Spur",
                body.Key.SystemAddress));
    }


    private static void AssertEligible(
        BodyEnvironmentFacts body,
        GalacticRegion region)
    {
        ExobiologyOccurrenceMatch match =
            Match(
                body,
                region);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    private static void AssertIndeterminate(
        BodyEnvironmentFacts body)
    {
        AssertIndeterminate(
            body,
            Region(
                18,
                "Inner Orion Spur",
                body.Key.SystemAddress));
    }


    private static void AssertIndeterminate(
        BodyEnvironmentFacts body,
        GalacticRegion region)
    {
        ExobiologyOccurrenceMatch match =
            Match(
                body,
                region);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    private static ExobiologyOccurrenceMatch Match(
        BodyEnvironmentFacts body)
    {
        return Match(
            body,
            Region(
                18,
                "Inner Orion Spur",
                body.Key.SystemAddress));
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
                ExobiologyGenus.Tubus),
            match =>
                match.Rule.SpeciesName ==
                    "Tubus Compagibus");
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
        string bodyName = "CODEX-04 Tubus Compagibus synthetic body",
        string planetClass = "Rocky body",
        string? atmosphereType = "CarbonDioxide",
        double? temperatureK = 175.0,
        double? gravityG = 0.10,
        double? pressurePa = 100.0,
        string volcanism = "")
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
                    "2026-08-19T22:00:00Z"));
    }
}
