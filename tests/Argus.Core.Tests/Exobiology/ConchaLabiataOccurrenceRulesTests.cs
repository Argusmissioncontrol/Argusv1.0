using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

public sealed class ConchaLabiataOccurrenceRulesTests
{
    private const long TestSystemAddress = 990000001101;
    private const double StandardGravityMetersPerSecondSquared = 9.80665;

    [Fact]
    public void Labiata_CarriesConservativeSourceAttributedPartialPath()
    {
        ExobiologyOccurrenceRule rule = Rule();

        Assert.Equal("$Codex_Ent_Conchas_03", rule.SpeciesId);
        Assert.Equal("Concha Labiata", rule.SpeciesName);
        Assert.Equal(ExobiologyGenus.Concha, rule.Genus);
        Assert.Equal(ExobiologyOccurrenceConfidence.SpecialistReference, rule.Confidence);
        Assert.Equal(ExobiologyOccurrenceCoverage.Partial, rule.Coverage);

        ExobiologyOccurrenceConditionSet path =
            Assert.Single(rule.ConditionSets);

        Assert.Equal(new[] { "CarbonDioxide" }, path.AtmosphereTypes);

        Assert.Equal(
            new[]
            {
                "Rocky body",
                "High metal content body"
            },
            path.PlanetClasses);

        ExobiologyNumericConstraint temperature =
            Assert.IsType<ExobiologyNumericConstraint>(
                path.SurfaceTemperatureK);

        Assert.Null(temperature.Minimum);
        Assert.Equal(190.0, temperature.Maximum);
        Assert.False(temperature.MaximumInclusive);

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

        ExobiologyValueEntry value =
            Assert.IsType<ExobiologyValueEntry>(
                ExobiologyValueCatalogue.Find(rule.SpeciesId));

        Assert.Equal("Concha Labiata", value.SpeciesName);
        Assert.Equal(2_352_400, value.BaseValue);

        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Concha));
    }

    [Fact]
    public void Labiata_RockyCarbonDioxideBelow190K_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    temperatureK: 189.999)));
    }

    [Fact]
    public void Labiata_HmcCarbonDioxide_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    planetClass: "High metal content body",
                    temperatureK: 170.0)));
    }

    [Fact]
    public void Labiata_Exactly190K_RemainsUnsupported()
    {
        AssertUnsupported(
            Match(
                Body(
                    temperatureK: 190.0)));
    }

    [Fact]
    public void Labiata_ExactlyPoint27G_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    gravityG: 0.27)));
    }

    [Fact]
    public void Labiata_AbovePoint27G_RemainsUnsupported()
    {
        AssertUnsupported(
            Match(
                Body(
                    gravityG: 0.270001)));
    }

    [Fact]
    public void Labiata_CarbonDioxideRich_IsNotSilentlyPromoted()
    {
        AssertUnsupported(
            Match(
                Body(
                    atmosphereType: "CarbonDioxideRich")));
    }

    [Fact]
    public void Labiata_MissingAtmosphere_IsExplicitlyIndeterminate()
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
    public void Labiata_MissingPlanetClass_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    planetClass: string.Empty));

        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            nameof(BodyEnvironmentFacts.PlanetClass),
            match.MissingFacts);
    }

    [Fact]
    public void Labiata_MissingTemperature_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    temperatureK: null));

        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            nameof(BodyEnvironmentFacts.SurfaceTemperature),
            match.MissingFacts);
    }

    [Fact]
    public void Labiata_MissingGravity_IsExplicitlyIndeterminate()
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
    public void Labiata_PressureAndVolcanismAreNotPromoted()
    {
        AssertEligible(
            Match(
                Body(
                    pressurePa: 999999.0,
                    volcanism: "Major Water Magma")));
    }

    private static ExobiologyOccurrenceRule Rule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule => rule.SpeciesName == "Concha Labiata");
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
                    "Concha Labiata");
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

        Assert.Equal(
            ExobiologyOccurrenceCoverage.Partial,
            match.Rule.Coverage);
    }

    private static BodyEnvironmentFacts Body(
        string planetClass = "Rocky body",
        string? atmosphereType = "CarbonDioxide",
        double? temperatureK = 180.0,
        double? gravityG = 0.20,
        double? pressurePa = 100.0,
        string? volcanism = "")
    {
        return new BodyEnvironmentFacts(
            Key:
                new BodyEnvironmentKey(
                    TestSystemAddress,
                    1),
            BodyName:
                "CODEX-04 Concha Labiata synthetic body",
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
                    "2026-08-22T03:00:00Z"));
    }
}