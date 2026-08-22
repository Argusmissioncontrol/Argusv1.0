using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class FumerolaNitrisOccurrenceRulesTests
{
    private const long TestSystemAddress =
        990000000804;

    private const double StandardGravityMetersPerSecondSquared =
        9.80665;


    [Fact]
    public void Nitris_CarriesExactlyOneApprovedSpecialistPartialPath()
    {
        ExobiologyOccurrenceRule rule =
            Rule();


        Assert.Equal(
            "$Codex_Ent_Fumerolas_03",
            rule.SpeciesId);

        Assert.Equal(
            "Fumerola Nitris",
            rule.SpeciesName);

        Assert.Equal(
            ExobiologyGenus.Fumerola,
            rule.Genus);

        Assert.Equal(
            ExobiologyOccurrenceConfidence.SpecialistReference,
            rule.Confidence);

        Assert.Equal(
            ExobiologyOccurrenceCoverage.Partial,
            rule.Coverage);


        ExobiologyValueEntry value =
            Assert.IsType<ExobiologyValueEntry>(
                ExobiologyValueCatalogue.Find(
                    rule.SpeciesId));

        Assert.Equal(
            "Fumerola Nitris",
            value.SpeciesName);

        Assert.Equal(
            7_500_900,
            value.BaseValue);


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
                "Nitrogen"
            },
            path.AtmosphereTypes);

        Assert.Equal(
            new[]
            {
                "Icy body"
            },
            path.PlanetClasses);


        Assert.Equal(
            ExobiologyVolcanismRequirement.ContainsAny,
            path.VolcanismRequirement);

        Assert.Equal(
            new[]
            {
                "nitrogen",
                "ammonia"
            },
            path.VolcanismContainsAny);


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


        Assert.Null(
            path.SurfaceTemperatureK);

        Assert.Null(
            path.SurfacePressurePa);

        Assert.Empty(
            path.ExcludedAtmosphereTypes);

        Assert.Empty(
            path.GalacticRegionIds);

        Assert.Empty(
            path.ExcludedGalacticRegionIds);

        Assert.Null(
            path.RequiredSystemAddress);


        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Fumerola));
    }


    [Fact]
    public void Nitris_NitrogenIcyWithNitrogenVolcanism_IsEligible()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                volcanism:
                    "Minor Nitrogen Magma");


        AssertEligible(
            match);
    }


    [Fact]
    public void Nitris_NitrogenIcyWithAmmoniaVolcanism_IsEligible()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                volcanism:
                    "Major Ammonia Magma");


        AssertEligible(
            match);
    }


    [Fact]
    public void Nitris_ExactlyPoint27G_IsEligible()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                gravityG:
                    0.27,
                volcanism:
                    "Minor Nitrogen Magma");


        AssertEligible(
            match);
    }


    [Fact]
    public void Nitris_DoesNotInventMinimumGravity()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                gravityG:
                    0.001,
                volcanism:
                    "Minor Nitrogen Magma");


        AssertEligible(
            match);
    }


    [Fact]
    public void Nitris_AbovePoint27G_RemainsUnsupportedNotDisproven()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                gravityG:
                    0.275,
                volcanism:
                    "Minor Nitrogen Magma");


        AssertUnsupported(
            match);
    }


    [Fact]
    public void Nitris_RockyIceBody_IsNotPromoted()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                planetClass:
                    "Rocky ice body",
                volcanism:
                    "Minor Nitrogen Magma");


        AssertUnsupported(
            match);
    }


    [Fact]
    public void Nitris_RockyBody_IsNotPromoted()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                planetClass:
                    "Rocky body",
                volcanism:
                    "Minor Nitrogen Magma");


        AssertUnsupported(
            match);
    }


    [Fact]
    public void Nitris_NonNitrogenAtmosphere_IsNotPromoted()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                atmosphereType:
                    "Neon",
                volcanism:
                    "Minor Nitrogen Magma");


        AssertUnsupported(
            match);
    }


    [Fact]
    public void Nitris_NonQualifyingVolcanism_IsNotPromoted()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                volcanism:
                    "Minor Water Magma");


        AssertUnsupported(
            match);
    }


    [Fact]
    public void Nitris_TemperatureAndPressure_AreNotPromoted()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                temperatureK:
                    500.0,
                pressurePa:
                    null,
                volcanism:
                    "Minor Nitrogen Magma");


        AssertEligible(
            match);
    }


    [Fact]
    public void Nitris_MissingAtmosphere_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                atmosphereType:
                    null,
                volcanism:
                    "Minor Nitrogen Magma");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.AtmosphereType),
            match.MissingFacts);
    }


    [Fact]
    public void Nitris_MissingGravity_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                gravityG:
                    null,
                volcanism:
                    "Minor Nitrogen Magma");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.SurfaceGravity),
            match.MissingFacts);
    }


    [Fact]
    public void Nitris_MissingVolcanism_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                volcanism:
                    null);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.Volcanism),
            match.MissingFacts);
    }


    private static ExobiologyOccurrenceRule Rule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                    "Fumerola Nitris");
    }


    private static ExobiologyOccurrenceMatch Match(
        string planetClass = "Icy body",
        string? atmosphereType = "Nitrogen",
        double? temperatureK = 70.0,
        double? gravityG = 0.20,
        double? pressurePa = 100.0,
        string? volcanism = "Minor Nitrogen Magma")
    {
        BodyEnvironmentFacts body =
            new BodyEnvironmentFacts(
                Key:
                    new BodyEnvironmentKey(
                        TestSystemAddress,
                        1),
                BodyName:
                    "CODEX-04 Fumerola Nitris synthetic body",
                PlanetClass:
                    planetClass,
                Atmosphere:
                    atmosphereType is null
                        ? null
                        : "thin " +
                            atmosphereType +
                            " atmosphere",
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
                    0.02,
                Radius:
                    1_500_000.0,
                LatestObservedAtUtc:
                    DateTimeOffset.Parse(
                        "2026-08-21T21:30:00Z"));


        return Assert.Single(
            ExobiologyOccurrenceCatalogue.Evaluate(
                body,
                ExobiologyGenus.Fumerola),
            match =>
                match.Rule.SpeciesName ==
                    "Fumerola Nitris");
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
    }
}