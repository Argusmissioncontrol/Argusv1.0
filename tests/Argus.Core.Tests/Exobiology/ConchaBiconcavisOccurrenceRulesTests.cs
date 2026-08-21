using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class ConchaBiconcavisOccurrenceRulesTests
{
    private const long TestSystemAddress =
        990000000901;

    private const double StandardGravityMetersPerSecondSquared =
        9.80665;


    [Fact]
    public void Biconcavis_CarriesExactlyOneApprovedSpecialistPartialPath()
    {
        ExobiologyOccurrenceRule rule =
            Rule();


        Assert.Equal(
            "$Codex_Ent_Conchas_04",
            rule.SpeciesId);

        Assert.Equal(
            "Concha Biconcavis",
            rule.SpeciesName);

        Assert.Equal(
            ExobiologyGenus.Concha,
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
                    "$Codex_Ent_Conchas_04"));

        Assert.Equal(
            "Concha Biconcavis",
            value.SpeciesName);

        Assert.Equal(
            19_010_800,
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
                "Rocky body",
                "High metal content body"
            },
            path.PlanetClasses);


        Assert.Null(
            path.SurfaceTemperatureK);

        Assert.Null(
            path.SurfacePressurePa);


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


        Assert.Equal(
            ExobiologyVolcanismRequirement.Unspecified,
            path.VolcanismRequirement);

        Assert.Empty(
            path.GalacticRegionIds);

        Assert.Empty(
            path.ExcludedGalacticRegionIds);

        Assert.Null(
            path.RequiredSystemAddress);


        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Concha));
    }


    [Fact]
    public void Biconcavis_RockyNitrogenAtPointTwoSevenG_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    planetClass:
                        "Rocky body",
                    atmosphereType:
                        "Nitrogen",
                    gravityG:
                        0.27)));
    }


    [Fact]
    public void Biconcavis_HighMetalContentNitrogenAtPointTwoSevenG_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    planetClass:
                        "High metal content body",
                    atmosphereType:
                        "Nitrogen",
                    gravityG:
                        0.27)));
    }


    [Fact]
    public void Biconcavis_NoMinimumGravity_IsRepresented()
    {
        AssertEligible(
            Match(
                Body(
                    gravityG:
                        0.001)));
    }


    [Fact]
    public void Biconcavis_PointTwoSevenFiveG_IsNotPromoted()
    {
        AssertUnsupported(
            Match(
                Body(
                    gravityG:
                        0.275)));
    }


    [Fact]
    public void Biconcavis_CarbonDioxide_IsUnsupportedByRepresentedPartialPath()
    {
        AssertUnsupported(
            Match(
                Body(
                    atmosphereType:
                        "CarbonDioxide")));
    }


    [Fact]
    public void Biconcavis_IcyBody_IsUnsupportedByRepresentedPartialPath()
    {
        AssertUnsupported(
            Match(
                Body(
                    planetClass:
                        "Icy body")));
    }


    [Fact]
    public void Biconcavis_TemperatureOutsideEmpiricalPopulation_DoesNotBlockApprovedPath()
    {
        AssertEligible(
            Match(
                Body(
                    temperatureK:
                        500.0)));
    }


    [Fact]
    public void Biconcavis_MissingTemperature_DoesNotBlockApprovedPath()
    {
        AssertEligible(
            Match(
                Body(
                    temperatureK:
                        null)));
    }


    [Fact]
    public void Biconcavis_MissingPressure_DoesNotBlockApprovedPath()
    {
        AssertEligible(
            Match(
                Body(
                    pressurePa:
                        null)));
    }


    [Fact]
    public void Biconcavis_UnrelatedVolcanism_DoesNotBlockApprovedPath()
    {
        AssertEligible(
            Match(
                Body(
                    volcanism:
                        "Major Silicate Vapour Geysers")));
    }


    [Fact]
    public void Biconcavis_MissingAtmosphere_IsExplicitlyIndeterminate()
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
            "AtmosphereType",
            match.MissingFacts);
    }


    [Fact]
    public void Biconcavis_MissingBodyClass_IsExplicitlyIndeterminate()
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
            "PlanetClass",
            match.MissingFacts);
    }


    [Fact]
    public void Biconcavis_MissingGravity_IsExplicitlyIndeterminate()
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
            "SurfaceGravity",
            match.MissingFacts);
    }


    private static ExobiologyOccurrenceRule Rule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                    "Concha Biconcavis");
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
        BodyEnvironmentFacts body)
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.Evaluate(
                body,
                ExobiologyGenus.Concha),
            match =>
                match.Rule.SpeciesName ==
                    "Concha Biconcavis");
    }


    private static BodyEnvironmentFacts Body(
        long systemAddress = TestSystemAddress,
        int bodyId = 1,
        string bodyName = "CODEX-04 Concha Biconcavis synthetic body",
        string planetClass = "Rocky body",
        string? atmosphereType = "Nitrogen",
        double? temperatureK = 47.0,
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
                    "2026-08-21T20:30:00Z"));
    }
}