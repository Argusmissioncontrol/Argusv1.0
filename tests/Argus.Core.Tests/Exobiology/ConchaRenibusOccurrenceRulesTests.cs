using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

public sealed class ConchaRenibusOccurrenceRulesTests
{
    private const long TestSystemAddress = 990000001001;
    private const double StandardGravityMetersPerSecondSquared = 9.80665;

    [Fact]
    public void Renibus_CarriesApprovedTwoPathPartialContract()
    {
        ExobiologyOccurrenceRule rule = Rule();

        Assert.Equal("$Codex_Ent_Conchas_01", rule.SpeciesId);
        Assert.Equal("Concha Renibus", rule.SpeciesName);
        Assert.Equal(ExobiologyGenus.Concha, rule.Genus);
        Assert.Equal(
            ExobiologyOccurrenceConfidence.SpecialistReference,
            rule.Confidence);
        Assert.Equal(
            ExobiologyOccurrenceCoverage.Partial,
            rule.Coverage);

        IReadOnlyList<ExobiologyOccurrenceConditionSet> paths =
            Assert.IsAssignableFrom<IReadOnlyList<ExobiologyOccurrenceConditionSet>>(
                rule.ConditionSets);

        Assert.Equal(2, paths.Count);

        ExobiologyOccurrenceConditionSet carbonDioxide =
            Assert.Single(
                paths,
                path =>
                    path.AtmosphereTypes.SequenceEqual(
                        new[] { "CarbonDioxide" }));

        ExobiologyOccurrenceConditionSet water =
            Assert.Single(
                paths,
                path =>
                    path.AtmosphereTypes.SequenceEqual(
                        new[] { "Water" }));

        AssertCommonPath(carbonDioxide);
        AssertCommonPath(water);

        ExobiologyNumericConstraint temperature =
            Assert.IsType<ExobiologyNumericConstraint>(
                carbonDioxide.SurfaceTemperatureK);

        Assert.Equal(180.0, temperature.Minimum);
        Assert.True(temperature.MinimumInclusive);
        Assert.Equal(195.0, temperature.Maximum);
        Assert.True(temperature.MaximumInclusive);

        Assert.Null(water.SurfaceTemperatureK);

        ExobiologyValueEntry value =
            Assert.IsType<ExobiologyValueEntry>(
                ExobiologyValueCatalogue.Find(
                    rule.SpeciesId));

        Assert.Equal("Concha Renibus", value.SpeciesName);
        Assert.Equal(4_572_400, value.BaseValue);

        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Concha));
    }

    [Fact]
    public void Renibus_CarbonDioxideRockyAt180K_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    atmosphereType: "CarbonDioxide",
                    temperatureK: 180.0)));
    }

    [Fact]
    public void Renibus_CarbonDioxideHmcAt195K_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    planetClass: "High metal content body",
                    atmosphereType: "CarbonDioxide",
                    temperatureK: 195.0)));
    }

    [Fact]
    public void Renibus_WaterRocky_IsEligibleWithoutTemperatureRequirement()
    {
        AssertEligible(
            Match(
                Body(
                    atmosphereType: "Water",
                    temperatureK: null)));
    }

    [Fact]
    public void Renibus_WaterHmc_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    planetClass: "High metal content body",
                    atmosphereType: "Water")));
    }

    [Fact]
    public void Renibus_CarbonDioxideBelow180K_RemainsUnsupported()
    {
        AssertUnsupported(
            Match(
                Body(
                    atmosphereType: "CarbonDioxide",
                    temperatureK: 179.999)));
    }

    [Fact]
    public void Renibus_CarbonDioxideAbove195K_RemainsUnsupported()
    {
        AssertUnsupported(
            Match(
                Body(
                    atmosphereType: "CarbonDioxide",
                    temperatureK: 195.001)));
    }

    [Fact]
    public void Renibus_RichAtmosphereFormsRemainUnpromoted()
    {
        AssertUnsupported(
            Match(
                Body(
                    atmosphereType: "CarbonDioxideRich")));

        AssertUnsupported(
            Match(
                Body(
                    atmosphereType: "WaterRich")));
    }

    [Fact]
    public void Renibus_AmmoniaAndMethaneEmpiricalBranchesRemainUnpromoted()
    {
        AssertUnsupported(
            Match(
                Body(
                    atmosphereType: "Ammonia")));

        AssertUnsupported(
            Match(
                Body(
                    atmosphereType: "Methane")));
    }

    [Fact]
    public void Renibus_ExactlyPoint27G_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    atmosphereType: "Water",
                    gravityG: 0.27)));
    }

    [Fact]
    public void Renibus_AbovePoint27G_RemainsUnsupported()
    {
        AssertUnsupported(
            Match(
                Body(
                    atmosphereType: "Water",
                    gravityG: 0.270001)));
    }

    [Fact]
    public void Renibus_MissingAtmosphere_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    atmosphereType: null));

        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            nameof(BodyEnvironmentFacts.AtmosphereType),
            match.MissingFacts);
    }

    [Fact]
    public void Renibus_MissingGravity_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    atmosphereType: "Water",
                    gravityG: null));

        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            nameof(BodyEnvironmentFacts.SurfaceGravity),
            match.MissingFacts);
    }

    [Fact]
    public void Renibus_PressureAndVolcanismAreNotPromoted()
    {
        AssertEligible(
            Match(
                Body(
                    atmosphereType: "Water",
                    pressurePa: 999999.0,
                    volcanism: "Major Silicate Vapour Geysers")));
    }

    private static void AssertCommonPath(
        ExobiologyOccurrenceConditionSet path)
    {
        Assert.Equal(
            new[]
            {
                "Rocky body",
                "High metal content body"
            },
            path.PlanetClasses);

        ExobiologyNumericConstraint gravity =
            Assert.IsType<ExobiologyNumericConstraint>(
                path.SurfaceGravityG);

        Assert.Null(gravity.Minimum);
        Assert.Equal(0.27, gravity.Maximum);
        Assert.True(gravity.MaximumInclusive);

        Assert.Null(path.SurfacePressurePa);

        Assert.Equal(
            ExobiologyVolcanismRequirement.Unspecified,
            path.VolcanismRequirement);

        Assert.Empty(path.GalacticRegionIds);
        Assert.Empty(path.ExcludedGalacticRegionIds);
        Assert.Null(path.RequiredSystemAddress);

        Assert.Equal(
            "Deep Space Network + Canonn Research + EDMC-BioScan",
            path.ProvenanceSource);

        string provenance =
            Assert.IsType<string>(
                path.ProvenanceNotes);

        Assert.Contains("105 Frontier journals", provenance);
        Assert.Contains("not promoted", provenance);
    }

    private static ExobiologyOccurrenceRule Rule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                    "Concha Renibus");
    }

    private static ExobiologyOccurrenceMatch Match(
        BodyEnvironmentFacts body)
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.Evaluate(
                body,
                ExobiologyGenus.Concha),
            match =>
                match.Rule.SpeciesName ==
                    "Concha Renibus");
    }

    private static void AssertEligible(
        ExobiologyOccurrenceMatch match)
    {
        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(match.MissingFacts);
    }

    private static void AssertUnsupported(
        ExobiologyOccurrenceMatch match)
    {
        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(match.MissingFacts);
    }

    private static BodyEnvironmentFacts Body(
        string planetClass = "Rocky body",
        string? atmosphereType = "CarbonDioxide",
        double? temperatureK = 185.0,
        double? gravityG = 0.10,
        double? pressurePa = 100.0,
        string? volcanism = "")
    {
        return new BodyEnvironmentFacts(
            Key:
                new BodyEnvironmentKey(
                    TestSystemAddress,
                    1),
            BodyName:
                "CODEX-04 Concha Renibus synthetic body",
            PlanetClass:
                planetClass,
            Atmosphere:
                atmosphereType is null
                    ? null
                    : "thin " + atmosphereType + " atmosphere",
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
                    "2026-08-22T02:00:00Z"));
    }
}