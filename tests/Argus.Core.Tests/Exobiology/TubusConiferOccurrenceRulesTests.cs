using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class TubusConiferOccurrenceRulesTests
{
    private const long TestSystemAddress =
        90000000001;

    private const double StandardGravityMetersPerSecondSquared =
        9.80665;


    [Fact]
    public void Conifer_CarriesBoundedPerseusPartialPath()
    {
        ExobiologyOccurrenceRule rule =
            Rule();


        Assert.Equal(
            "$Codex_Ent_Tubus_01",
            rule.SpeciesId);

        Assert.Equal(
            "Tubus Conifer",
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
                3,
                30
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
            "196.10",
            provenance);

        Assert.Contains(
            "197 K",
            provenance);

        Assert.Contains(
            "0.153 g",
            provenance);

        Assert.Contains(
            "not promoted",
            provenance);


        ExobiologyValueEntry value =
            Assert.IsType<ExobiologyValueEntry>(
                ExobiologyValueCatalogue.Find(
                    rule.SpeciesId));

        Assert.Equal(
            "Tubus Conifer",
            value.SpeciesName);

        Assert.Equal(
            2_415_500,
            value.BaseValue);


        ExobiologyOccurrenceRule[] tubusRules =
            ExobiologyOccurrenceCatalogue.All
                .Where(
                    candidate =>
                        candidate.Genus ==
                        ExobiologyGenus.Tubus)
                .ToArray();


        Assert.Equal(
            4,
            tubusRules.Length);

        Assert.Contains(
            tubusRules,
            candidate =>
                candidate.SpeciesName ==
                "Tubus Cavas");

        Assert.Contains(
            tubusRules,
            candidate =>
                candidate.SpeciesName ==
                "Tubus Rosarium");

        Assert.Contains(
            tubusRules,
            candidate =>
                candidate.SpeciesName ==
                "Tubus Sororibus");

        Assert.Contains(
            tubusRules,
            candidate =>
                candidate.SpeciesName ==
                "Tubus Conifer");


        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Tubus));
    }


    [Fact]
    public void Conifer_MidBandPerseusEnvironment_IsEligible()
    {
        AssertEligible(
            Body(
                temperatureK:
                    175.0,
                gravityG:
                    0.10));
    }


    [Fact]
    public void Conifer_LowerTemperatureBoundary_IsInclusive()
    {
        AssertEligible(
            Body(
                temperatureK:
                    160.0));
    }


    [Fact]
    public void Conifer_UpperTemperatureBoundary_IsInclusive()
    {
        AssertEligible(
            Body(
                temperatureK:
                    190.0));
    }


    [Fact]
    public void Conifer_CanonnLowTemperatureObservation_RemainsIndeterminate()
    {
        AssertIndeterminate(
            Body(
                temperatureK:
                    150.96));
    }


    [Fact]
    public void Conifer_BioScanUpperTemperatureObservation_RemainsIndeterminate()
    {
        AssertIndeterminate(
            Body(
                temperatureK:
                    197.0));
    }


    [Fact]
    public void Conifer_AtPointOneFiveG_IsEligible()
    {
        AssertEligible(
            Body(
                gravityG:
                    0.15));
    }


    [Fact]
    public void Conifer_BioScanPointOneFiveThreeG_RemainsIndeterminate()
    {
        AssertIndeterminate(
            Body(
                gravityG:
                    0.153));
    }


    [Theory]
    [InlineData(
        1,
        "Galactic Centre")]
    [InlineData(
        3,
        "Ryker's Hope")]
    [InlineData(
        30,
        "Perseus Arm")]
    public void Conifer_SupportedCanonicalRegions_AreEligible(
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
    public void Conifer_UnrelatedKnownRegion_RemainsIndeterminate()
    {
        AssertIndeterminate(
            Body(),
            Region(
                21,
                "Sagittarius-Carina Arm"));
    }


    [Fact]
    public void Conifer_CarbonDioxideRich_IsNotSilentlyInvented()
    {
        AssertIndeterminate(
            Body(
                atmosphereType:
                    "CarbonDioxideRich"));
    }


    [Fact]
    public void Conifer_HighMetalContentBody_IsNotSilentlyInvented()
    {
        AssertIndeterminate(
            Body(
                planetClass:
                    "High metal content body"));
    }


    [Fact]
    public void Conifer_Pressure_IsNotMandatory()
    {
        AssertEligible(
            Body(
                pressurePa:
                    null));
    }


    [Theory]
    [InlineData("")]
    [InlineData("Major Water Geysers")]
    public void Conifer_Volcanism_IsNotMandatory(
        string volcanism)
    {
        AssertEligible(
            Body(
                volcanism:
                    volcanism));
    }


    [Fact]
    public void Conifer_MissingAtmosphereKnowledge_IsExplicitlyIndeterminate()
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
    public void Conifer_MissingTemperatureKnowledge_IsExplicitlyIndeterminate()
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
    public void Conifer_MissingGravityKnowledge_IsExplicitlyIndeterminate()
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
    public void Conifer_MissingRegionKnowledge_IsExplicitlyIndeterminate()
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
                "Tubus Conifer");
    }


    private static void AssertEligible(
        BodyEnvironmentFacts body)
    {
        AssertEligible(
            body,
            Region(
                1,
                "Galactic Centre"));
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
                1,
                "Galactic Centre"));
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
                1,
                "Galactic Centre"));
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
                    "Tubus Conifer");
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


    private static BodyEnvironmentFacts Body(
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
                    TestSystemAddress,
                    1),
            BodyName:
                "CODEX-04 Tubus Conifer synthetic body",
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
                    "2026-08-19T21:30:00Z"));
    }
}
