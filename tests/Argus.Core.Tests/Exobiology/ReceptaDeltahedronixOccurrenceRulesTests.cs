using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

public sealed class ReceptaDeltahedronixOccurrenceRulesTests
{
    private const long TestSystemAddress = 990000001103;
    private const double StandardGravityMetersPerSecondSquared = 9.80665;

    [Fact]
    public void Deltahedronix_CarriesConservativeCodexDsnPartialPath()
    {
        ExobiologyOccurrenceRule rule = Rule();

        Assert.Equal("$Codex_Ent_Recepta_02", rule.SpeciesId);
        Assert.Equal("Recepta Deltahedronix", rule.SpeciesName);
        Assert.Equal(ExobiologyGenus.Recepta, rule.Genus);
        Assert.Equal(ExobiologyOccurrenceConfidence.SpecialistReference, rule.Confidence);
        Assert.Equal(ExobiologyOccurrenceCoverage.Partial, rule.Coverage);

        ExobiologyOccurrenceConditionSet path =
            Assert.Single(rule.ConditionSets);

        Assert.Equal(
            new[] { "SulphurDioxide" },
            path.AtmosphereTypes);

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

        Assert.Null(path.SurfaceTemperatureK);
        Assert.Null(path.SurfacePressurePa);

        Assert.Equal(
            ExobiologyVolcanismRequirement.Unspecified,
            path.VolcanismRequirement);

        ExobiologyValueEntry value =
            Assert.IsType<ExobiologyValueEntry>(
                ExobiologyValueCatalogue.Find(rule.SpeciesId));

        Assert.Equal(
            "Recepta Deltahedronix",
            value.SpeciesName);

        Assert.Equal(
            16_202_800,
            value.BaseValue);

        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Recepta));
    }

    [Fact]
    public void Deltahedronix_SulphurDioxideRocky_IsEligible()
    {
        AssertEligible(
            Match(
                Body()));
    }

    [Fact]
    public void Deltahedronix_SulphurDioxideHmc_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    planetClass:
                        "High metal content body")));
    }

    [Fact]
    public void Deltahedronix_ExactlyPoint27G_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    gravityG:
                        0.27)));
    }

    [Fact]
    public void Deltahedronix_AbovePoint27G_RemainsUnsupported()
    {
        AssertUnsupported(
            Match(
                Body(
                    gravityG:
                        0.270001)));
    }

    [Fact]
    public void Deltahedronix_BuggedCarbonDioxideAndOxygenRemainUnpromoted()
    {
        AssertUnsupported(
            Match(
                Body(
                    atmosphereType:
                        "CarbonDioxide")));

        AssertUnsupported(
            Match(
                Body(
                    atmosphereType:
                        "Oxygen")));
    }

    [Fact]
    public void Deltahedronix_IcyAndRockyIceBreadthRemainUnpromoted()
    {
        AssertUnsupported(
            Match(
                Body(
                    planetClass:
                        "Icy body")));

        AssertUnsupported(
            Match(
                Body(
                    planetClass:
                        "Rocky ice body")));
    }

    [Fact]
    public void Deltahedronix_So2CompositionDoesNotRedefinePrimaryAtmosphere()
    {
        AssertUnsupported(
            Match(
                Body(
                    atmosphereType:
                        "CarbonDioxide",
                    atmosphereComposition:
                        new[]
                        {
                            new AtmosphericConstituent(
                                "CarbonDioxide",
                                90.0),

                            new AtmosphericConstituent(
                                "SulphurDioxide",
                                10.0)
                        })));
    }

    [Fact]
    public void Deltahedronix_MissingAtmosphere_IsExplicitlyIndeterminate()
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
    public void Deltahedronix_MissingPlanetClass_IsExplicitlyIndeterminate()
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
    public void Deltahedronix_MissingGravity_IsExplicitlyIndeterminate()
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
    public void Deltahedronix_TemperaturePressureAndVolcanismAreNotPromoted()
    {
        AssertEligible(
            Match(
                Body(
                    temperatureK:
                        500.0,
                    pressurePa:
                        999999.0,
                    volcanism:
                        "Major Water Magma")));
    }

    private static ExobiologyOccurrenceRule Rule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                    "Recepta Deltahedronix");
    }

    private static ExobiologyOccurrenceMatch Match(
        BodyEnvironmentFacts body)
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.Evaluate(
                body,
                ExobiologyGenus.Recepta),
            match =>
                match.Rule.SpeciesName ==
                    "Recepta Deltahedronix");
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
        string? atmosphereType = "SulphurDioxide",
        double? temperatureK = 180.0,
        double? gravityG = 0.20,
        double? pressurePa = 100.0,
        string? volcanism = "",
        IReadOnlyList<AtmosphericConstituent>? atmosphereComposition = null)
    {
        IReadOnlyList<AtmosphericConstituent>? composition =
            atmosphereComposition;

        if (
            atmosphereComposition is null &&
            atmosphereType is not null
        )
        {
            composition =
                new[]
                {
                    new AtmosphericConstituent(
                        atmosphereType,
                        100.0)
                };
        }

        return new BodyEnvironmentFacts(
            Key:
                new BodyEnvironmentKey(
                    TestSystemAddress,
                    1),
            BodyName:
                "CODEX-04 Recepta Deltahedronix synthetic body",
            PlanetClass:
                planetClass,
            Atmosphere:
                atmosphereType is null
                    ? null
                    : "thin " + atmosphereType + " atmosphere",
            AtmosphereType:
                atmosphereType,
            AtmosphereComposition:
                composition,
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