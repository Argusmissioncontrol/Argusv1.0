using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

public sealed class FumerolaCarbosisOccurrenceRulesTests
{
    private const long TestSystemAddress = 990000001003;
    private const double StandardGravityMetersPerSecondSquared = 9.80665;

    [Fact]
    public void Carbosis_CarriesApprovedPartialContract()
    {
        ExobiologyOccurrenceRule rule = Rule();

        Assert.Equal("$Codex_Ent_Fumerolas_01", rule.SpeciesId);
        Assert.Equal("Fumerola Carbosis", rule.SpeciesName);
        Assert.Equal(ExobiologyGenus.Fumerola, rule.Genus);
        Assert.Equal(
            ExobiologyOccurrenceConfidence.SpecialistReference,
            rule.Confidence);
        Assert.Equal(
            ExobiologyOccurrenceCoverage.Partial,
            rule.Coverage);

        ExobiologyOccurrenceConditionSet path =
            Assert.Single(
                Assert.IsAssignableFrom<
                    IReadOnlyList<ExobiologyOccurrenceConditionSet>>(
                        rule.ConditionSets));

        Assert.Empty(path.AtmosphereTypes);

        Assert.Equal(
            new[] { "Helium" },
            path.ExcludedAtmosphereTypes);

        Assert.Equal(
            new[]
            {
                "Icy body",
                "Rocky ice body"
            },
            path.PlanetClasses);

        ExobiologyNumericConstraint gravity =
            Assert.IsType<ExobiologyNumericConstraint>(
                path.SurfaceGravityG);

        Assert.Null(gravity.Minimum);
        Assert.Equal(0.27, gravity.Maximum);
        Assert.True(gravity.MaximumInclusive);

        Assert.Equal(
            ExobiologyVolcanismRequirement.ContainsAny,
            path.VolcanismRequirement);

        Assert.Equal(
            new[]
            {
                "carbon dioxide",
                "methane"
            },
            path.VolcanismContainsAny);

        Assert.Null(path.SurfaceTemperatureK);
        Assert.Null(path.SurfacePressurePa);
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
        Assert.Contains("body-class", provenance);
        Assert.Contains("not promoted", provenance);

        ExobiologyValueEntry value =
            Assert.IsType<ExobiologyValueEntry>(
                ExobiologyValueCatalogue.Find(
                    rule.SpeciesId));

        Assert.Equal("Fumerola Carbosis", value.SpeciesName);
        Assert.Equal(6_284_600, value.BaseValue);

        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Fumerola));
    }

    [Fact]
    public void Carbosis_ArgonIcyWithCarbonDioxideGeysers_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    atmosphereType: "Argon",
                    volcanism: "Minor Carbon Dioxide Geysers")));
    }

    [Fact]
    public void Carbosis_MethaneRockyIceWithMethaneMagma_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    planetClass: "Rocky ice body",
                    atmosphereType: "Methane",
                    volcanism: "Minor Methane Magma")));
    }

    [Fact]
    public void Carbosis_HeliumAtmosphere_RemainsUnsupported()
    {
        AssertUnsupported(
            Match(
                Body(
                    atmosphereType: "Helium")));
    }

    [Fact]
    public void Carbosis_RockyBodyBreadth_RemainsUnpromoted()
    {
        AssertUnsupported(
            Match(
                Body(
                    planetClass: "Rocky body")));
    }

    [Fact]
    public void Carbosis_ExactlyPoint27G_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    gravityG: 0.27)));
    }

    [Fact]
    public void Carbosis_AbovePoint27G_RemainsUnsupported()
    {
        AssertUnsupported(
            Match(
                Body(
                    gravityG: 0.270001)));
    }

    [Fact]
    public void Carbosis_NonCarbonOrMethaneVolcanism_RemainsUnsupported()
    {
        AssertUnsupported(
            Match(
                Body(
                    volcanism: "Minor Water Geysers")));
    }

    [Fact]
    public void Carbosis_DoesNotInventMinimumGravity()
    {
        AssertEligible(
            Match(
                Body(
                    gravityG: 0.001)));
    }

    [Fact]
    public void Carbosis_MissingAtmosphere_IsExplicitlyIndeterminate()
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
    public void Carbosis_MissingGravity_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    gravityG: null));

        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            nameof(BodyEnvironmentFacts.SurfaceGravity),
            match.MissingFacts);
    }

    [Fact]
    public void Carbosis_MissingVolcanism_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    volcanism: null));

        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            nameof(BodyEnvironmentFacts.Volcanism),
            match.MissingFacts);
    }

    [Fact]
    public void Carbosis_TemperatureAndPressureAreNotPromoted()
    {
        AssertEligible(
            Match(
                Body(
                    temperatureK: 500.0,
                    pressurePa: 999999.0)));
    }

    private static ExobiologyOccurrenceRule Rule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                    "Fumerola Carbosis");
    }

    private static ExobiologyOccurrenceMatch Match(
        BodyEnvironmentFacts body)
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.Evaluate(
                body,
                ExobiologyGenus.Fumerola),
            match =>
                match.Rule.SpeciesName ==
                    "Fumerola Carbosis");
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
        string planetClass = "Icy body",
        string? atmosphereType = "Argon",
        double? temperatureK = 100.0,
        double? gravityG = 0.10,
        double? pressurePa = 100.0,
        string? volcanism = "Minor Carbon Dioxide Geysers")
    {
        return new BodyEnvironmentFacts(
            Key:
                new BodyEnvironmentKey(
                    TestSystemAddress,
                    1),
            BodyName:
                "CODEX-04 Fumerola Carbosis synthetic body",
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