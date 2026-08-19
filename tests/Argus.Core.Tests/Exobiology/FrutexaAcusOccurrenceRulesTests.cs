using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class FrutexaAcusOccurrenceRulesTests
{
    private const long TestSystemAddress =
        990000000702;

    private const double StandardGravityMetersPerSecondSquared =
        9.80665;


    [Fact]
    public void Acus_CarriesFieldCorroboratedConservativePartialPath()
    {
        ExobiologyOccurrenceRule rule =
            Rule();


        Assert.Equal(
            "$Codex_Ent_Shrubs_02",
            rule.SpeciesId);

        Assert.Equal(
            "Frutexa Acus",
            rule.SpeciesName);

        Assert.Equal(
            ExobiologyGenus.Frutexa,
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


        Assert.Empty(
            path.GalacticRegionIds);

        Assert.Empty(
            path.ExcludedGalacticRegionIds);

        Assert.Null(
            path.RequiredSystemAddress);

        Assert.Null(
            path.SurfacePressurePa);

        Assert.Equal(
            ExobiologyVolcanismRequirement.Unspecified,
            path.VolcanismRequirement);


        Assert.Equal(
            "Deep Space Network + Canonn Research + EDMC-BioScan + Commander Frontier journals",
            path.ProvenanceSource);


        string provenance =
            Assert.IsType<string>(
                path.ProvenanceNotes);


        Assert.Contains(
            "56.47",
            provenance);

        Assert.Contains(
            "196.74",
            provenance);

        Assert.Contains(
            "197 K",
            provenance);

        Assert.Contains(
            "0.237 g",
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
            "not promoted",
            provenance);


        ExobiologyValueEntry value =
            Assert.IsType<ExobiologyValueEntry>(
                ExobiologyValueCatalogue.Find(
                    rule.SpeciesId));

        Assert.Equal(
            "Frutexa Acus",
            value.SpeciesName);

        Assert.Equal(
            7_774_700,
            value.BaseValue);


        ExobiologyOccurrenceRule[] frutexaRules =
            ExobiologyOccurrenceCatalogue.All
                .Where(
                    candidate =>
                        candidate.Genus ==
                        ExobiologyGenus.Frutexa)
                .ToArray();


        Assert.Single(
            frutexaRules);

        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Frutexa));
    }


    [Fact]
    public void Acus_MidBandEnvironment_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    temperatureK:
                        175.0,
                    gravityG:
                        0.10)));
    }


    [Fact]
    public void Acus_NoMinimumTemperature_IsRepresented()
    {
        AssertEligible(
            Match(
                Body(
                    temperatureK:
                        56.47)));
    }


    [Fact]
    public void Acus_JustBelow195K_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    temperatureK:
                        194.999)));
    }


    [Fact]
    public void Acus_At195K_IsOutsideExclusiveMaximumAndRemainsIndeterminate()
    {
        AssertUnsupported(
            Match(
                Body(
                    temperatureK:
                        195.0)));
    }


    [Fact]
    public void Acus_Canonn196Point74KObservation_RemainsIndeterminate()
    {
        AssertUnsupported(
            Match(
                Body(
                    temperatureK:
                        196.74)));
    }


    [Fact]
    public void Acus_BioScan197KObservation_RemainsIndeterminate()
    {
        AssertUnsupported(
            Match(
                Body(
                    temperatureK:
                        197.0)));
    }


    [Fact]
    public void Acus_AtPointTwoSevenG_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    gravityG:
                        0.27)));
    }


    [Fact]
    public void Acus_AbovePointTwoSevenG_RemainsIndeterminate()
    {
        AssertUnsupported(
            Match(
                Body(
                    gravityG:
                        0.270001)));
    }


    [Fact]
    public void Acus_BioScanPointTwoThreeSevenGCeiling_IsNotPromoted()
    {
        AssertEligible(
            Match(
                Body(
                    gravityG:
                        0.237)));
    }


    [Fact]
    public void Acus_InnerOrionSpur_IsEligibleWithoutRegionalRequirement()
    {
        AssertEligible(
            Match(
                Body(),
                Region(
                    18,
                    "Inner Orion Spur")));
    }


    [Fact]
    public void Acus_GalacticCentre_IsEligibleWithoutRegionalRequirement()
    {
        AssertEligible(
            Match(
                Body(),
                Region(
                    1,
                    "Galactic Centre")));
    }


    [Fact]
    public void Acus_PerseusArm_IsEligibleWithoutRegionalRequirement()
    {
        AssertEligible(
            Match(
                Body(),
                Region(
                    30,
                    "Perseus Arm")));
    }


    [Fact]
    public void Acus_MissingRegionKnowledge_DoesNotBlockRegionFreePath()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body());


        AssertEligible(
            match);

        Assert.DoesNotContain(
            "GalacticRegion",
            match.MissingFacts);
    }


    [Fact]
    public void Acus_CommanderHip60247Body_IsEligible()
    {
        const long systemAddress =
            182309701995;


        ExobiologyOccurrenceMatch match =
            Match(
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


        AssertEligible(
            match);
    }


    [Fact]
    public void Acus_CommanderWregoeQhGc258Body_IsEligible()
    {
        const long systemAddress =
            2283211657946;


        ExobiologyOccurrenceMatch match =
            Match(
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


        AssertEligible(
            match);
    }


    [Fact]
    public void Acus_CarbonDioxideRich_IsNotSilentlyInvented()
    {
        AssertUnsupported(
            Match(
                Body(
                    atmosphereType:
                        "CarbonDioxideRich")));
    }


    [Fact]
    public void Acus_HighMetalContentBody_IsNotSilentlyInvented()
    {
        AssertUnsupported(
            Match(
                Body(
                    planetClass:
                        "High metal content body")));
    }


    [Fact]
    public void Acus_AmmoniaAtmosphere_IsNotSilentlyInvented()
    {
        AssertUnsupported(
            Match(
                Body(
                    atmosphereType:
                        "Ammonia")));
    }


    [Fact]
    public void Acus_MissingAtmosphereKnowledge_IsExplicitlyIndeterminate()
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
    public void Acus_EmptyPlanetClassKnowledge_IsExplicitlyIndeterminate()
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
    public void Acus_MissingTemperatureKnowledge_IsExplicitlyIndeterminate()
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
    public void Acus_MissingGravityKnowledge_IsExplicitlyIndeterminate()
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
    public void Acus_Pressure_IsNotMadeMandatory()
    {
        AssertEligible(
            Match(
                Body(
                    pressurePa:
                        null)));
    }


    [Fact]
    public void Acus_Volcanism_IsNotMadeMandatory()
    {
        AssertEligible(
            Match(
                Body(
                    volcanism:
                        "Major Water Geysers")));
    }


    private static ExobiologyOccurrenceRule Rule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                    "Frutexa Acus");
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
                    "Frutexa Acus");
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
        string bodyName = "CODEX-04 Frutexa Acus synthetic body",
        string planetClass = "Rocky body",
        string? atmosphereType = "CarbonDioxide",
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
                    "2026-08-19T22:30:00Z"));
    }
}
