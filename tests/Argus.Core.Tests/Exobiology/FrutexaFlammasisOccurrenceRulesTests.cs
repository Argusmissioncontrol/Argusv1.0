using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class FrutexaFlammasisOccurrenceRulesTests
{
    private const long TestSystemAddress =
        990000000704;

    private const double StandardGravityMetersPerSecondSquared =
        9.80665;


    [Fact]
    public void Flammasis_CarriesExactlyOneApprovedSpecialistPartialPath()
    {
        ExobiologyOccurrenceRule rule =
            Rule();

        Assert.Equal(
            "$Codex_Ent_Shrubs_04",
            rule.SpeciesId);

        Assert.Equal(
            "Frutexa Flammasis",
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


        IReadOnlyList<string> atmospheres =
            Assert.IsAssignableFrom<IReadOnlyList<string>>(
                path.AtmosphereTypes);

        Assert.Equal(
            new[]
            {
                "Ammonia"
            },
            atmospheres);


        IReadOnlyList<string> planetClasses =
            Assert.IsAssignableFrom<IReadOnlyList<string>>(
                path.PlanetClasses);

        Assert.Equal(
            new[]
            {
                "Rocky body"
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


        IReadOnlyList<int> regions =
            Assert.IsAssignableFrom<IReadOnlyList<int>>(
                path.GalacticRegionIds);

        Assert.Equal(
            new[]
            {
                1,
                4,
                9,
                26
            },
            regions);


        Assert.Null(
            path.SurfaceTemperatureK);

        Assert.Null(
            path.SurfacePressurePa);

        Assert.Equal(
            ExobiologyVolcanismRequirement.Unspecified,
            path.VolcanismRequirement);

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
            "152-177 K",
            provenance);

        Assert.Contains(
            "0.0135",
            provenance);

        Assert.Contains(
            "Insignificant",
            provenance);

        Assert.Contains(
            "Scutum-Centaurus",
            provenance);

        Assert.Contains(
            "Odin's Hold",
            provenance);

        Assert.Contains(
            "Galactic Centre",
            provenance);

        Assert.Contains(
            "105 Frontier journals",
            provenance);
    }


    [Fact]
    public void Flammasis_ValueIdentityAndFrutexaCompletenessRemainCorrect()
    {
        ExobiologyValueEntry value =
            Assert.IsType<ExobiologyValueEntry>(
                ExobiologyValueCatalogue.Find(
                    "$Codex_Ent_Shrubs_04"));

        Assert.Equal(
            "Frutexa Flammasis",
            value.SpeciesName);

        Assert.Equal(
            10_326_000,
            value.BaseValue);

        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Frutexa));
    }


    [Fact]
    public void Flammasis_GalacticCentre_IsEligible()
    {
        AssertEligible(
            Match(
                Body(),
                Region(
                    1,
                    "Galactic Centre")));
    }


    [Fact]
    public void Flammasis_OdinsHold_IsEligible()
    {
        AssertEligible(
            Match(
                Body(),
                Region(
                    4,
                    "Odin's Hold")));
    }


    [Fact]
    public void Flammasis_InnerScutumCentaurusArm_IsEligible()
    {
        AssertEligible(
            Match(
                Body(),
                Region(
                    9,
                    "Inner Scutum-Centaurus Arm")));
    }


    [Fact]
    public void Flammasis_OuterScutumCentaurusArm_IsEligible()
    {
        AssertEligible(
            Match(
                Body(),
                Region(
                    26,
                    "Outer Scutum-Centaurus Arm")));
    }


    [Fact]
    public void Flammasis_KnownOutsideRegion_RemainsPartialIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(),
                Region(
                    30,
                    "Perseus Arm"));

        AssertUnsupported(
            match);
    }


    [Fact]
    public void Flammasis_MissingRegionKnowledge_IsExplicitlyIndeterminate()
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


    [Fact]
    public void Flammasis_AtPointTwoSevenG_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    gravityG:
                        0.27),
                Region(
                    9,
                    "Inner Scutum-Centaurus Arm")));
    }


    [Fact]
    public void Flammasis_AbovePointTwoSevenG_RemainsIndeterminate()
    {
        AssertUnsupported(
            Match(
                Body(
                    gravityG:
                        0.270001),
                Region(
                    9,
                    "Inner Scutum-Centaurus Arm")));
    }


    [Fact]
    public void Flammasis_BioScanPointTwoSevenSixG_IsNotPromotedAsCeiling()
    {
        AssertUnsupported(
            Match(
                Body(
                    gravityG:
                        0.276),
                Region(
                    9,
                    "Inner Scutum-Centaurus Arm")));
    }


    [Fact]
    public void Flammasis_NoMinimumGravity_IsInvented()
    {
        AssertEligible(
            Match(
                Body(
                    gravityG:
                        0.01),
                Region(
                    9,
                    "Inner Scutum-Centaurus Arm")));
    }


    [Fact]
    public void Flammasis_MissingGravityKnowledge_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    gravityG:
                        null),
                Region(
                    9,
                    "Inner Scutum-Centaurus Arm"));

        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.SurfaceGravity),
            match.MissingFacts);
    }


    [Fact]
    public void Flammasis_CarbonDioxide_RemainsOutsideRepresentedPartialKnowledge()
    {
        AssertUnsupported(
            Match(
                Body(
                    atmosphereType:
                        "CarbonDioxide"),
                Region(
                    9,
                    "Inner Scutum-Centaurus Arm")));
    }


    [Fact]
    public void Flammasis_HighMetalContent_RemainsOutsideRepresentedPartialKnowledge()
    {
        AssertUnsupported(
            Match(
                Body(
                    planetClass:
                        "High metal content body"),
                Region(
                    9,
                    "Inner Scutum-Centaurus Arm")));
    }


    [Fact]
    public void Flammasis_MissingAtmosphereKnowledge_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    atmosphereType:
                        null),
                Region(
                    9,
                    "Inner Scutum-Centaurus Arm"));

        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.AtmosphereType),
            match.MissingFacts);
    }


    [Fact]
    public void Flammasis_EmptyPlanetClassKnowledge_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    planetClass:
                        string.Empty),
                Region(
                    9,
                    "Inner Scutum-Centaurus Arm"));

        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.PlanetClass),
            match.MissingFacts);
    }


    [Fact]
    public void Flammasis_MissingTemperatureKnowledge_DoesNotBlockPath()
    {
        AssertEligible(
            Match(
                Body(
                    temperatureK:
                        null),
                Region(
                    9,
                    "Inner Scutum-Centaurus Arm")));
    }


    [Fact]
    public void Flammasis_HighTemperature_IsNotRejectedByObservedEnvelope()
    {
        AssertEligible(
            Match(
                Body(
                    temperatureK:
                        400.0),
                Region(
                    9,
                    "Inner Scutum-Centaurus Arm")));
    }


    [Fact]
    public void Flammasis_LowTemperature_IsNotRejectedByObservedEnvelope()
    {
        AssertEligible(
            Match(
                Body(
                    temperatureK:
                        100.0),
                Region(
                    9,
                    "Inner Scutum-Centaurus Arm")));
    }


    [Fact]
    public void Flammasis_MissingPressureKnowledge_DoesNotBlockPath()
    {
        AssertEligible(
            Match(
                Body(
                    pressurePa:
                        null),
                Region(
                    9,
                    "Inner Scutum-Centaurus Arm")));
    }


    [Fact]
    public void Flammasis_NoVolcanism_IsCompatibleWithoutBecomingMandatory()
    {
        AssertEligible(
            Match(
                Body(
                    volcanism:
                        ""),
                Region(
                    9,
                    "Inner Scutum-Centaurus Arm")));
    }


    [Fact]
    public void Flammasis_UnrelatedVolcanism_IsNotInventedAsExclusion()
    {
        AssertEligible(
            Match(
                Body(
                    volcanism:
                        "Major Silicate Vapour Geysers"),
                Region(
                    9,
                    "Inner Scutum-Centaurus Arm")));
    }


    [Fact]
    public void Flammasis_RegionMatchingUsesCanonicalIdNotDisplayName()
    {
        AssertEligible(
            Match(
                Body(),
                Region(
                    9,
                    "Definitely Not The Canonical Display Name")));
    }


    private static ExobiologyOccurrenceRule Rule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                    "Frutexa Flammasis");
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
                    "Frutexa Flammasis");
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
        string bodyName = "CODEX-04 Frutexa Flammasis synthetic body",
        string planetClass = "Rocky body",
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
                    "2026-08-20T14:29:10Z"));
    }
}
