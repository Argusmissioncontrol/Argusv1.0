using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

public sealed class FumerolaExtremusOccurrenceRulesTests
{
    private const long TestSystemAddress = 990000001102;
    private const double StandardGravityMetersPerSecondSquared = 9.80665;

    [Fact]
    public void Extremus_CarriesConservativeDsnPartialPath()
    {
        ExobiologyOccurrenceRule rule = Rule();

        Assert.Equal("$Codex_Ent_Fumerolas_02", rule.SpeciesId);
        Assert.Equal("Fumerola Extremus", rule.SpeciesName);
        Assert.Equal(ExobiologyGenus.Fumerola, rule.Genus);
        Assert.Equal(ExobiologyOccurrenceConfidence.SpecialistReference, rule.Confidence);
        Assert.Equal(ExobiologyOccurrenceCoverage.Partial, rule.Coverage);

        ExobiologyOccurrenceConditionSet path =
            Assert.Single(rule.ConditionSets);

        Assert.Empty(path.AtmosphereTypes);
        Assert.Equal(
            new[] { "Helium" },
            path.ExcludedAtmosphereTypes);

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

        Assert.Equal(
            ExobiologyVolcanismRequirement.ContainsAny,
            path.VolcanismRequirement);

        Assert.Equal(
            new[]
            {
                "silicate",
                "iron",
                "metallic",
                "rocky"
            },
            path.VolcanismContainsAny);

        Assert.Null(path.SurfaceTemperatureK);
        Assert.Null(path.SurfacePressurePa);

        ExobiologyValueEntry value =
            Assert.IsType<ExobiologyValueEntry>(
                ExobiologyValueCatalogue.Find(rule.SpeciesId));

        Assert.Equal("Fumerola Extremus", value.SpeciesName);
        Assert.Equal(16_202_800, value.BaseValue);

        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Fumerola));
    }

    [Fact]
    public void Extremus_RockySilicateVolcanism_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    volcanism:
                        "Minor Silicate Vapour Geysers")));
    }

    [Fact]
    public void Extremus_HmcIronVolcanism_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    planetClass:
                        "High metal content body",
                    volcanism:
                        "Major Iron Magma")));
    }

    [Fact]
    public void Extremus_HmcMetallicVolcanism_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    planetClass:
                        "High metal content body",
                    volcanism:
                        "Major Metallic Magma")));
    }

    [Fact]
    public void Extremus_RockyVolcanism_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    volcanism:
                        "Minor Rocky Magma")));
    }

    [Fact]
    public void Extremus_HeliumAtmosphere_RemainsUnsupported()
    {
        AssertUnsupported(
            Match(
                Body(
                    atmosphereType:
                        "Helium")));
    }

    [Fact]
    public void Extremus_IcyBody_RemainsUnsupported()
    {
        AssertUnsupported(
            Match(
                Body(
                    planetClass:
                        "Icy body")));
    }

    [Fact]
    public void Extremus_ConflictingAmmoniaAndNitrogenVolcanismRemainUnpromoted()
    {
        AssertUnsupported(
            Match(
                Body(
                    volcanism:
                        "Minor Ammonia Magma")));

        AssertUnsupported(
            Match(
                Body(
                    volcanism:
                        "Minor Nitrogen Magma")));
    }

    [Fact]
    public void Extremus_ExactlyPoint27G_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    gravityG:
                        0.27)));
    }

    [Fact]
    public void Extremus_AbovePoint27G_RemainsUnsupported()
    {
        AssertUnsupported(
            Match(
                Body(
                    gravityG:
                        0.270001)));
    }

    [Fact]
    public void Extremus_MissingAtmosphere_IsExplicitlyIndeterminate()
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
            nameof(BodyEnvironmentFacts.AtmosphereType),
            match.MissingFacts);
    }

    [Fact]
    public void Extremus_MissingPlanetClass_IsExplicitlyIndeterminate()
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
            nameof(BodyEnvironmentFacts.PlanetClass),
            match.MissingFacts);
    }

    [Fact]
    public void Extremus_MissingGravity_IsExplicitlyIndeterminate()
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
            nameof(BodyEnvironmentFacts.SurfaceGravity),
            match.MissingFacts);
    }

    [Fact]
    public void Extremus_MissingVolcanism_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    volcanism:
                        null));

        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            nameof(BodyEnvironmentFacts.Volcanism),
            match.MissingFacts);
    }

    [Fact]
    public void Extremus_TemperatureAndPressureAreNotPromoted()
    {
        AssertEligible(
            Match(
                Body(
                    temperatureK:
                        500.0,
                    pressurePa:
                        999999.0)));
    }

    private static ExobiologyOccurrenceRule Rule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                    "Fumerola Extremus");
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
                    "Fumerola Extremus");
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
        string? atmosphereType = "Argon",
        double? temperatureK = 100.0,
        double? gravityG = 0.20,
        double? pressurePa = 100.0,
        string? volcanism = "Minor Silicate Vapour Geysers")
    {
        return new BodyEnvironmentFacts(
            Key:
                new BodyEnvironmentKey(
                    TestSystemAddress,
                    1),
            BodyName:
                "CODEX-04 Fumerola Extremus synthetic body",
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