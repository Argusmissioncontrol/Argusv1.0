using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class CactoidaVermisOccurrenceRulesTests
{
    private const long TestSystemAddress =
        990000000203;

    private const double StandardGravityMetersPerSecondSquared =
        9.80665;


    [Fact]
    public void Vermis_CarriesStrongWaterBaselinePartialPath()
    {
        ExobiologyOccurrenceRule rule =
            Rule();


        Assert.Equal(
            "$Codex_Ent_Cactoid_03",
            rule.SpeciesId);

        Assert.Equal(
            "Cactoida Vermis",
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
                "Water"
            },
            path.AtmosphereTypes);


        Assert.Equal(
            new[]
            {
                "Rocky body",
                "High metal content body"
            },
            path.PlanetClasses);


        Assert.Null(
            path.SurfaceTemperatureK);


        ExobiologyNumericConstraint gravity =
            Assert.IsType<ExobiologyNumericConstraint>(
                path.SurfaceGravityG);

        Assert.Equal(
            0.27,
            gravity.Maximum);

        Assert.False(
            gravity.MaximumInclusive);


        Assert.Equal(
            "Canonn Research + EDMC-BioScan + Deep Space Network",
            path.ProvenanceSource);


        string notes =
            Assert.IsType<string>(
                path.ProvenanceNotes);

        Assert.Contains(
            "SulphurDioxide",
            notes);

        Assert.Contains(
            "160-210 K",
            notes);

        Assert.Contains(
            "0.276 g",
            notes);

        Assert.Contains(
            "0.28 g",
            notes);

        Assert.Contains(
            "volcanism",
            notes,
            StringComparison.OrdinalIgnoreCase);

        Assert.Contains(
            "not promoted",
            notes);


        ExobiologyValueEntry value =
            Assert.IsType<ExobiologyValueEntry>(
                ExobiologyValueCatalogue.Find(
                    rule.SpeciesId));

        Assert.Equal(
            "Cactoida Vermis",
            value.SpeciesName);

        Assert.Equal(
            16_202_800,
            value.BaseValue);


        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Cactoida));
    }


    [Fact]
    public void Vermis_RockyWater_IsEligible()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                planetClass:
                    "Rocky body");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Vermis_HighMetalContentWater_IsEligible()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                planetClass:
                    "High metal content body");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Vermis_MissingTemperatureKnowledge_DoesNotInventARequirement()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                temperatureK:
                    null);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.DoesNotContain(
            "SurfaceTemperature",
            match.MissingFacts);
    }


    [Fact]
    public void Vermis_CurrentObservedHighWaterTemperature_RemainsEligible()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                temperatureK:
                    449.99);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);
    }


    [Fact]
    public void Vermis_MissingRegionKnowledge_DoesNotInventARestriction()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                region:
                    null);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.DoesNotContain(
            "GalacticRegion",
            match.MissingFacts);
    }


    [Fact]
    public void Vermis_UnrelatedKnownRegion_DoesNotInventARestriction()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                region:
                    Region(
                        18,
                        "Inner Orion Spur"));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);
    }


    [Fact]
    public void Vermis_NoVolcanism_IsEligible()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                volcanism:
                    string.Empty);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);
    }


    [Fact]
    public void Vermis_WaterVolcanism_IsNotMadeMandatoryOrExclusive()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                volcanism:
                    "Minor Water Magma");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);
    }


    [Fact]
    public void Vermis_SulphurDioxideBranch_IsPreservedButNotPromoted()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                atmosphereType:
                    "SulphurDioxide");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Vermis_WaterRich_IsNotSilentlyInvented()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                atmosphereType:
                    "WaterRich");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Vermis_AtPointTwoSevenG_RemainsIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                gravityG:
                    0.27);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Vermis_UnsupportedBodyClass_RemainsIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                planetClass:
                    "Icy body");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Vermis_MissingAtmosphereKnowledge_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                atmosphereType:
                    null);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            "AtmosphereType",
            match.MissingFacts);
    }


    private static ExobiologyOccurrenceRule Rule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                    "Cactoida Vermis");
    }


    private static ExobiologyOccurrenceMatch Match(
        string planetClass = "Rocky body",
        string? atmosphereType = "Water",
        double? temperatureK = 300.0,
        double? gravityG = 0.20,
        string volcanism = "",
        GalacticRegion? region = null)
    {
        BodyEnvironmentFacts body =
            new BodyEnvironmentFacts(
                Key:
                    new BodyEnvironmentKey(
                        TestSystemAddress,
                        3),
                BodyName:
                    "CODEX-04 Cactoida Vermis synthetic body",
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
                    1_000.0,
                Landable:
                    true,
                MassEM:
                    0.01,
                Radius:
                    1_000_000.0,
                LatestObservedAtUtc:
                    DateTimeOffset.Parse(
                        "2026-08-19T02:10:00Z"));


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
                    "Cactoida Vermis");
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