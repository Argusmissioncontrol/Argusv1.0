using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class ReceptaConditivusOccurrenceRulesTests
{
    private const long TestSystemAddress =
        990000000903;

    private const double StandardGravityMetersPerSecondSquared =
        9.80665;


    [Fact]
    public void Conditivus_CarriesExactlyOneConservativeSulphurDioxidePartialPath()
    {
        ExobiologyOccurrenceRule rule =
            Rule();


        Assert.Equal(
            "$Codex_Ent_Recepta_03",
            rule.SpeciesId);

        Assert.Equal(
            "Recepta Conditivus",
            rule.SpeciesName);

        Assert.Equal(
            ExobiologyGenus.Recepta,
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
            "Recepta Conditivus",
            value.SpeciesName);

        Assert.Equal(
            14_313_700,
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
                "SulphurDioxide"
            },
            path.AtmosphereTypes);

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

        Assert.Null(
            gravity.Minimum);

        Assert.Equal(
            0.27,
            gravity.Maximum);

        Assert.False(
            gravity.MaximumInclusive);


        Assert.Null(
            path.SurfaceTemperatureK);

        Assert.Null(
            path.SurfacePressurePa);

        Assert.Equal(
            ExobiologyVolcanismRequirement.Unspecified,
            path.VolcanismRequirement);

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
                ExobiologyGenus.Recepta));
    }


    [Fact]
    public void Conditivus_SulphurDioxideRockyBody_RemainsUnsupportedNotDisproven()
    {
        AssertUnsupported(
            Match(
                planetClass:
                    "Rocky body"));
    }


    [Fact]
    public void Conditivus_SulphurDioxideHighMetalContentBody_RemainsUnsupportedNotDisproven()
    {
        AssertUnsupported(
            Match(
                planetClass:
                    "High metal content body"));
    }


    [Fact]
    public void Conditivus_SulphurDioxideIcyBody_IsEligible()
    {
        AssertEligible(
            Match(
                planetClass:
                    "Icy body"));
    }


    [Fact]
    public void Conditivus_SulphurDioxideRockyIceBody_IsEligible()
    {
        AssertEligible(
            Match(
                planetClass:
                    "Rocky ice body"));
    }


    [Fact]
    public void Conditivus_JustBelowPoint27G_IsEligible()
    {
        AssertEligible(
            Match(
                gravityG:
                    0.269999));
    }


    [Fact]
    public void Conditivus_ExactlyPoint27G_RemainsUnsupportedNotDisproven()
    {
        AssertUnsupported(
            Match(
                gravityG:
                    0.27));
    }


    [Fact]
    public void Conditivus_DoesNotInventMinimumGravity()
    {
        AssertEligible(
            Match(
                gravityG:
                    0.001));
    }


    [Fact]
    public void Conditivus_AbovePoint27G_RemainsUnsupportedNotDisproven()
    {
        AssertUnsupported(
            Match(
                gravityG:
                    0.275));
    }


    [Fact]
    public void Conditivus_NonSulphurDioxidePrimaryAtmospheres_AreNotPromoted()
    {
        ExobiologyOccurrenceMatch carbonDioxide =
            Match(
                atmosphereType:
                    "CarbonDioxide");

        ExobiologyOccurrenceMatch oxygen =
            Match(
                atmosphereType:
                    "Oxygen");


        AssertUnsupported(
            carbonDioxide);

        AssertUnsupported(
            oxygen);
    }


    [Fact]
    public void Conditivus_CompositionTemperatureAndPressure_AreNotPromoted()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                temperatureK:
                    500.0,
                pressurePa:
                    null,
                includeAtmosphereComposition:
                    false);


        AssertEligible(
            match);
    }


    [Fact]
    public void Conditivus_Volcanism_IsNotMadeMandatory()
    {
        AssertEligible(
            Match(
                volcanism:
                    "Major Water Geysers"));
    }


    [Fact]
    public void Conditivus_MissingAtmosphere_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                atmosphereType:
                    null);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.AtmosphereType),
            match.MissingFacts);
    }


    [Fact]
    public void Conditivus_MissingPlanetClass_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                planetClass:
                    string.Empty);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.PlanetClass),
            match.MissingFacts);
    }


    [Fact]
    public void Conditivus_MissingGravity_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                gravityG:
                    null);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.SurfaceGravity),
            match.MissingFacts);
    }


    private static ExobiologyOccurrenceRule Rule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                    "Recepta Conditivus");
    }


    private static ExobiologyOccurrenceMatch Match(
        string planetClass = "Icy body",
        string? atmosphereType = "SulphurDioxide",
        double? temperatureK = 180.0,
        double? gravityG = 0.20,
        double? pressurePa = 100.0,
        string volcanism = "",
        bool includeAtmosphereComposition = true)
    {
        IReadOnlyList<AtmosphericConstituent>? composition =
            atmosphereType is null ||
            !includeAtmosphereComposition
                ? null
                : new[]
                {
                    new AtmosphericConstituent(
                        atmosphereType,
                        100.0)
                };


        BodyEnvironmentFacts body =
            new BodyEnvironmentFacts(
                Key:
                    new BodyEnvironmentKey(
                        TestSystemAddress,
                        1),
                BodyName:
                    "CODEX-04 Recepta Conditivus synthetic body",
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
                        "2026-08-22T01:30:00Z"));


        return Assert.Single(
            ExobiologyOccurrenceCatalogue.Evaluate(
                body,
                ExobiologyGenus.Recepta),
            match =>
                match.Rule.SpeciesName ==
                    "Recepta Conditivus");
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
}