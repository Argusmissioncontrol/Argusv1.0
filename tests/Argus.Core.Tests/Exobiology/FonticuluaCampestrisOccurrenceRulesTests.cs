using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class FonticuluaCampestrisOccurrenceRulesTests
{
    private const long TestSystemAddress =
        990000000302;

    private const double StandardGravityMetersPerSecondSquared =
        9.80665;


    [Fact]
    public void Campestris_CarriesStrongArgonIcePartialBaseline()
    {
        ExobiologyOccurrenceRule rule =
            Rule();


        Assert.Equal(
            "$Codex_Ent_Fonticulus_02",
            rule.SpeciesId);

        Assert.Equal(
            "Fonticulua Campestris",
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
                "Argon"
            },
            path.AtmosphereTypes);


        Assert.Equal(
            new[]
            {
                "Icy body",
                "Rocky ice body"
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
            "50.00-158.73 K",
            provenance);

        Assert.Contains(
            "50-150 K",
            provenance);

        Assert.Contains(
            "0.276 g",
            provenance);

        Assert.Contains(
            "0.28 g",
            provenance);

        Assert.Contains(
            "not promoted",
            provenance);


        ExobiologyValueEntry value =
            Assert.IsType<ExobiologyValueEntry>(
                ExobiologyValueCatalogue.Find(
                    rule.SpeciesId));

        Assert.Equal(
            "Fonticulua Campestris",
            value.SpeciesName);

        Assert.Equal(
            1_000_000,
            value.BaseValue);


        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Fonticulua));
    }


    [Theory]
    [InlineData("Icy body")]
    [InlineData("Rocky ice body")]
    public void Campestris_RepresentedIceClasses_AreEligible(
        string planetClass)
    {
        ExobiologyOccurrenceMatch match =
            Match(
                planetClass:
                    planetClass);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Campestris_BelowPointTwoSevenG_IsEligible()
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
    public void Campestris_AtPointTwoSevenG_RemainsIndeterminate()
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
    public void Campestris_MissingGravity_IsExplicitlyIndeterminate()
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
    public void Campestris_MissingTemperature_DoesNotInventARequirement()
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
    public void Campestris_UnrelatedKnownRegion_DoesNotInventARestriction()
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
    public void Campestris_Volcanism_IsNotMadeMandatory(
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
    public void Campestris_ArgonRich_IsNotSilentlyInvented()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                atmosphereType:
                    "ArgonRich");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Campestris_UnsupportedBodyClass_RemainsIndeterminate()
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
    public void Campestris_MissingAtmosphereKnowledge_IsExplicitlyIndeterminate()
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
                    "Fonticulua Campestris");
    }


    private static ExobiologyOccurrenceMatch Match(
        string planetClass = "Icy body",
        string? atmosphereType = "Argon",
        double? temperatureK = 100.0,
        double? gravityG = 0.20,
        string volcanism = "",
        GalacticRegion? region = null)
    {
        BodyEnvironmentFacts body =
            new BodyEnvironmentFacts(
                Key:
                    new BodyEnvironmentKey(
                        TestSystemAddress,
                        2),
                BodyName:
                    "CODEX-04 Fonticulua Campestris synthetic body",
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
                        "2026-08-19T19:30:00Z"));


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
                    "Fonticulua Campestris");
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