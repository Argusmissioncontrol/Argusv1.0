using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class ClypeusLacrimamOccurrenceRulesTests
{
    private const long TestSystemAddress =
        990000000801;

    private const double StandardGravityMetersPerSecondSquared =
        9.80665;


    [Fact]
    public void Lacrimam_CarriesApprovedSpecialistPartialMetadataAndTwoPaths()
    {
        ExobiologyOccurrenceRule rule =
            Rule();

        Assert.Equal(
            "$Codex_Ent_Clypeus_01",
            rule.SpeciesId);

        Assert.Equal(
            "Clypeus Lacrimam",
            rule.SpeciesName);

        Assert.Equal(
            ExobiologyGenus.Clypeus,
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
                    "$Codex_Ent_Clypeus_01"));

        Assert.Equal(
            "Clypeus Lacrimam",
            value.SpeciesName);

        Assert.Equal(
            8_418_000,
            value.BaseValue);


        IReadOnlyList<ExobiologyOccurrenceConditionSet> paths =
            Assert.IsAssignableFrom<
                IReadOnlyList<ExobiologyOccurrenceConditionSet>>(
                    rule.ConditionSets);

        Assert.Equal(
            2,
            paths.Count);


        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Clypeus));
    }


    [Fact]
    public void Lacrimam_CarbonDioxidePath_MatchesApprovedContract()
    {
        ExobiologyOccurrenceConditionSet path =
            Path(
                "CarbonDioxide");

        Assert.Equal(
            new[]
            {
                "CarbonDioxide"
            },
            path.AtmosphereTypes);

        Assert.Equal(
            new[]
            {
                "Rocky body"
            },
            path.PlanetClasses);


        ExobiologyNumericConstraint temperature =
            Assert.IsType<ExobiologyNumericConstraint>(
                path.SurfaceTemperatureK);

        Assert.Equal(
            190.0,
            temperature.Minimum);

        Assert.False(
            temperature.MinimumInclusive);

        Assert.Null(
            temperature.Maximum);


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


        Assert.Empty(
            path.GalacticRegionIds);

        Assert.Empty(
            path.ExcludedGalacticRegionIds);

        Assert.Null(
            path.SurfacePressurePa);

        Assert.Equal(
            ExobiologyVolcanismRequirement.Unspecified,
            path.VolcanismRequirement);

        Assert.Null(
            path.RequiredSystemAddress);
    }


    [Fact]
    public void Lacrimam_WaterPath_MatchesApprovedContract()
    {
        ExobiologyOccurrenceConditionSet path =
            Path(
                "Water");

        Assert.Equal(
            new[]
            {
                "Water"
            },
            path.AtmosphereTypes);

        Assert.Equal(
            new[]
            {
                "Rocky body"
            },
            path.PlanetClasses);


        ExobiologyNumericConstraint temperature =
            Assert.IsType<ExobiologyNumericConstraint>(
                path.SurfaceTemperatureK);

        Assert.Equal(
            190.0,
            temperature.Minimum);

        Assert.False(
            temperature.MinimumInclusive);

        Assert.Null(
            temperature.Maximum);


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


        Assert.Empty(
            path.GalacticRegionIds);

        Assert.Empty(
            path.ExcludedGalacticRegionIds);

        Assert.Null(
            path.SurfacePressurePa);

        Assert.Equal(
            ExobiologyVolcanismRequirement.Unspecified,
            path.VolcanismRequirement);

        Assert.Null(
            path.RequiredSystemAddress);
    }


    [Fact]
    public void Lacrimam_PreservesSourceDisagreementInProvenance()
    {
        ExobiologyOccurrenceRule rule =
            Rule();

        Assert.Contains(
            "Deep Space Network",
            rule.Source);

        Assert.Contains(
            "Canonn",
            rule.Source);

        Assert.Contains(
            "EDMC-BioScan",
            rule.Source);


        IReadOnlyList<ExobiologyOccurrenceConditionSet> paths =
            Assert.IsAssignableFrom<
                IReadOnlyList<ExobiologyOccurrenceConditionSet>>(
                    rule.ConditionSets);

        string provenance =
            string.Join(
                " ",
                paths.Select(
                    path =>
                        path.ProvenanceNotes ??
                        string.Empty));


        Assert.Contains(
            "190.00",
            provenance);

        Assert.Contains(
            "0.276",
            provenance);

        Assert.Contains(
            "105",
            provenance);

        Assert.Contains(
            "Water",
            provenance);

        Assert.Contains(
            "Partial",
            provenance);
    }


    [Fact]
    public void Lacrimam_CarbonDioxide_Above190AndAtGravityCeiling_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    atmosphereType:
                        "CarbonDioxide",
                    temperatureK:
                        190.001,
                    gravityG:
                        0.27)));
    }


    [Fact]
    public void Lacrimam_Water_Above190AndAtGravityCeiling_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    atmosphereType:
                        "Water",
                    temperatureK:
                        190.001,
                    gravityG:
                        0.27)));
    }


    [Fact]
    public void Lacrimam_CarbonDioxide_Exactly190_RemainsPartialIndeterminate()
    {
        AssertUnsupported(
            Match(
                Body(
                    atmosphereType:
                        "CarbonDioxide",
                    temperatureK:
                        190.0)));
    }


    [Fact]
    public void Lacrimam_Water_Exactly190_RemainsPartialIndeterminate()
    {
        AssertUnsupported(
            Match(
                Body(
                    atmosphereType:
                        "Water",
                    temperatureK:
                        190.0)));
    }


    [Fact]
    public void Lacrimam_Below190_RemainsPartialIndeterminate()
    {
        AssertUnsupported(
            Match(
                Body(
                    temperatureK:
                        189.999)));
    }


    [Fact]
    public void Lacrimam_ExactlyPointTwoSevenG_IsEligible()
    {
        AssertEligible(
            Match(
                Body(
                    gravityG:
                        0.27)));
    }


    [Fact]
    public void Lacrimam_AbovePointTwoSevenG_RemainsPartialIndeterminate()
    {
        AssertUnsupported(
            Match(
                Body(
                    gravityG:
                        0.270001)));
    }


    [Fact]
    public void Lacrimam_MissingTemperature_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    temperatureK:
                        null));

        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Contains(
            "SurfaceTemperature",
            match.MissingFacts);
    }


    [Fact]
    public void Lacrimam_MissingGravity_IsExplicitlyIndeterminate()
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


    [Fact]
    public void Lacrimam_UnsupportedAtmosphere_RemainsPartialIndeterminate()
    {
        AssertUnsupported(
            Match(
                Body(
                    atmosphereType:
                        "Ammonia")));
    }


    [Fact]
    public void Lacrimam_MissingAtmosphere_IsExplicitlyIndeterminate()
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
    public void Lacrimam_UnsupportedBodyClass_RemainsPartialIndeterminate()
    {
        AssertUnsupported(
            Match(
                Body(
                    planetClass:
                        "High metal content body")));
    }


    [Fact]
    public void Lacrimam_MissingBodyClass_IsExplicitlyIndeterminate()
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
    public void Lacrimam_MissingPressure_DoesNotBlockApprovedPath()
    {
        AssertEligible(
            Match(
                Body(
                    pressurePa:
                        null)));
    }


    [Fact]
    public void Lacrimam_UnrelatedVolcanism_DoesNotBlockApprovedPath()
    {
        AssertEligible(
            Match(
                Body(
                    volcanism:
                        "Major Water Magma")));
    }


    private static ExobiologyOccurrenceRule Rule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                    "Clypeus Lacrimam");
    }


    private static ExobiologyOccurrenceConditionSet Path(
        string atmosphereType)
    {
        ExobiologyOccurrenceRule rule =
            Rule();

        IReadOnlyList<ExobiologyOccurrenceConditionSet> paths =
            Assert.IsAssignableFrom<
                IReadOnlyList<ExobiologyOccurrenceConditionSet>>(
                    rule.ConditionSets);

        return Assert.Single(
            paths,
            path =>
                path.AtmosphereTypes.Count == 1 &&
                path.AtmosphereTypes[0] ==
                    atmosphereType);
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
        var context =
            new ExobiologyOccurrenceContext(
                Body:
                    body,
                GalacticRegion:
                    null);

        return Assert.Single(
            ExobiologyOccurrenceCatalogue.Evaluate(
                context,
                ExobiologyGenus.Clypeus),
            match =>
                match.Rule.SpeciesName ==
                    "Clypeus Lacrimam");
    }


    private static BodyEnvironmentFacts Body(
        long systemAddress = TestSystemAddress,
        int bodyId = 1,
        string bodyName = "CODEX-04 Clypeus Lacrimam synthetic body",
        string planetClass = "Rocky body",
        string? atmosphereType = "CarbonDioxide",
        double? temperatureK = 191.0,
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
                    "2026-08-21T19:00:00Z"));
    }
}
