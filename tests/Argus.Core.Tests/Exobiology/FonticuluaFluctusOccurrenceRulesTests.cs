using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class FonticuluaFluctusOccurrenceRulesTests
{
    private const long TestSystemAddress =
        990000000305;

    private const double StandardGravityMetersPerSecondSquared =
        9.80665;


    [Fact]
    public void Fluctus_CarriesSourcedOxygenIcyPartialPath()
    {
        ExobiologyOccurrenceRule rule =
            Rule();


        Assert.Equal(
            "$Codex_Ent_Fonticulus_05",
            rule.SpeciesId);

        Assert.Equal(
            "Fonticulua Fluctus",
            rule.SpeciesName);

        Assert.Equal(
            ExobiologyGenus.Fonticulua,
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
                "Oxygen"
            },
            path.AtmosphereTypes);


        Assert.Equal(
            new[]
            {
                "Icy body"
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
            "Deep Space Network + Canonn Research + EDMC-BioScan",
            path.ProvenanceSource);


        string provenance =
            Assert.IsType<string>(
                path.ProvenanceNotes);


        Assert.Contains(
            "Rocky ice body",
            provenance);

        Assert.Contains(
            "143.80-199.44 K",
            provenance);

        Assert.Contains(
            "143-200 K",
            provenance);

        Assert.Contains(
            "0.24-0.27 g",
            provenance);

        Assert.Contains(
            "0.235-0.276 g",
            provenance);

        Assert.Contains(
            "not promoted",
            provenance);


        ExobiologyValueEntry value =
            Assert.IsType<ExobiologyValueEntry>(
                ExobiologyValueCatalogue.Find(
                    rule.SpeciesId));

        Assert.Equal(
            "Fonticulua Fluctus",
            value.SpeciesName);

        Assert.Equal(
            20_000_000,
            value.BaseValue);


        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Fonticulua));
    }


    [Fact]
    public void Fluctus_IcyOxygen_IsEligible()
    {
        ExobiologyOccurrenceMatch match =
            Match();


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Fluctus_BelowPointTwoSevenG_IsEligible()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                gravityG:
                    0.269);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Fluctus_AtPointTwoSevenG_RemainsIndeterminate()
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
    public void Fluctus_MissingGravity_IsExplicitlyIndeterminate()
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


    [Fact]
    public void Fluctus_MissingTemperature_DoesNotInventARequirement()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                temperatureK:
                    null);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.DoesNotContain(
            nameof(
                BodyEnvironmentFacts.SurfaceTemperature),
            match.MissingFacts);
    }


    [Fact]
    public void Fluctus_UnrelatedKnownRegion_DoesNotInventARestriction()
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

        Assert.DoesNotContain(
            "GalacticRegion",
            match.MissingFacts);
    }


    [Theory]
    [InlineData("")]
    [InlineData("Minor Water Magma")]
    public void Fluctus_Volcanism_IsNotMadeMandatory(
        string volcanism)
    {
        ExobiologyOccurrenceMatch match =
            Match(
                volcanism:
                    volcanism);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);
    }


    [Fact]
    public void Fluctus_DsnOnlyRockyIceBreadth_IsPreservedButNotPromoted()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                planetClass:
                    "Rocky ice body");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Fluctus_UnrelatedAtmosphere_RemainsIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                atmosphereType:
                    "Argon");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Fluctus_UnsupportedBodyClass_RemainsIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                planetClass:
                    "High metal content body");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Fluctus_MissingAtmosphereKnowledge_IsExplicitlyIndeterminate()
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


    private static ExobiologyOccurrenceRule Rule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                    "Fonticulua Fluctus");
    }


    private static ExobiologyOccurrenceMatch Match(
        string planetClass = "Icy body",
        string? atmosphereType = "Oxygen",
        double? temperatureK = 170.0,
        double? gravityG = 0.20,
        string volcanism = "",
        GalacticRegion? region = null)
    {
        BodyEnvironmentFacts body =
            new BodyEnvironmentFacts(
                Key:
                    new BodyEnvironmentKey(
                        TestSystemAddress,
                        5),
                BodyName:
                    "CODEX-04 Fonticulua Fluctus synthetic body",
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
                        "2026-08-19T20:10:00Z"));


        var context =
            new ExobiologyOccurrenceContext(
                Body:
                    body,
                GalacticRegion:
                    region);


        return Assert.Single(
            ExobiologyOccurrenceCatalogue.Evaluate(
                context,
                ExobiologyGenus.Fonticulua),
            match =>
                match.Rule.SpeciesName ==
                    "Fonticulua Fluctus");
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