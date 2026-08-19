using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class FonticuluaLapidaOccurrenceRulesTests
{
    private const long TestSystemAddress =
        990000000304;

    private const double StandardGravityMetersPerSecondSquared =
        9.80665;


    [Fact]
    public void Lapida_CarriesConservativeNitrogenIcePartialPath()
    {
        ExobiologyOccurrenceRule rule =
            Rule();


        Assert.Equal(
            "$Codex_Ent_Fonticulus_04",
            rule.SpeciesId);

        Assert.Equal(
            "Fonticulua Lapida",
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


        Assert.Single(
            path.AtmosphereTypes);

        Assert.Equal(
            "Nitrogen",
            path.AtmosphereTypes[0]);


        Assert.Equal(
            2,
            path.PlanetClasses.Count);

        Assert.Contains(
            "Icy body",
            path.PlanetClasses);

        Assert.Contains(
            "Rocky ice body",
            path.PlanetClasses);


        ExobiologyNumericConstraint gravity =
            Assert.IsType<ExobiologyNumericConstraint>(
                path.SurfaceGravityG);

        Assert.True(
            gravity.Maximum.HasValue);

        Assert.Equal(
            0.27,
            gravity.Maximum.GetValueOrDefault());

        Assert.False(
            gravity.MaximumInclusive);


        Assert.Contains(
            "Canonn Bioforge",
            path.ProvenanceSource);

        Assert.Contains(
            "0.620059549",
            path.ProvenanceNotes);

        Assert.Contains(
            "1492.063913",
            path.ProvenanceNotes);


        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Fonticulua));


        ExobiologyValueEntry? value =
            ExobiologyValueCatalogue.Find(
                "$Codex_Ent_Fonticulus_04");

        Assert.NotNull(
            value);

        Assert.Equal(
            "Fonticulua Lapida",
            value!.SpeciesName);

        Assert.Equal(
            3_111_000,
            value.BaseValue);
    }


    [Theory]
    [InlineData("Icy body")]
    [InlineData("Rocky ice body")]
    public void Lapida_RepresentedIceBodyClasses_AreEligible(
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
    public void Lapida_BelowPointTwoSevenG_IsEligible()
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
    public void Lapida_AtPointTwoSevenG_RemainsIndeterminate()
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


    [Theory]
    [InlineData(0.275)]
    [InlineData(0.620059549301519)]
    public void Lapida_HigherEmpiricalAndOutlierGravity_RemainIndeterminate(
        double gravityG)
    {
        ExobiologyOccurrenceMatch match =
            Match(
                gravityG:
                    gravityG);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Lapida_MissingGravityKnowledge_IsExplicitlyIndeterminate()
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
    public void Lapida_MissingTemperature_DoesNotInventRequirement()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                temperatureK:
                    null);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Lapida_UnrelatedRegion_DoesNotInventRestriction()
    {
        GalacticRegion unrelatedRegion =
            new GalacticRegion(
                SystemAddress:
                    TestSystemAddress,
                RegionId:
                    999,
                RegionName:
                    "Synthetic unrelated region");


        ExobiologyOccurrenceMatch match =
            Match(
                region:
                    unrelatedRegion);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Lapida_WaterGeysers_DoNotInventVolcanismRequirement()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                volcanism:
                    "Major Water Geysers");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Lapida_UnsupportedKnownAtmosphereOrBody_RemainsIndeterminate()
    {
        ExobiologyOccurrenceMatch wrongAtmosphere =
            Match(
                atmosphereType:
                    "Argon");

        ExobiologyOccurrenceMatch wrongBody =
            Match(
                planetClass:
                    "High metal content world");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            wrongAtmosphere.Status);

        Assert.Empty(
            wrongAtmosphere.MissingFacts);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            wrongBody.Status);

        Assert.Empty(
            wrongBody.MissingFacts);
    }


    [Fact]
    public void Lapida_MissingAtmosphereKnowledge_IsExplicitlyIndeterminate()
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
                    "Fonticulua Lapida");
    }


    private static ExobiologyOccurrenceMatch Match(
        string planetClass = "Icy body",
        string? atmosphereType = "Nitrogen",
        double? temperatureK = 70.0,
        double? gravityG = 0.20,
        string volcanism = "",
        GalacticRegion? region = null)
    {
        BodyEnvironmentFacts body =
            new BodyEnvironmentFacts(
                Key:
                    new BodyEnvironmentKey(
                        TestSystemAddress,
                        4),
                BodyName:
                    "CODEX-04 Fonticulua Lapida synthetic body",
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
                    100.0,
                Landable:
                    true,
                MassEM:
                    0.01,
                Radius:
                    1_000_000.0,
                LatestObservedAtUtc:
                    DateTimeOffset.Parse(
                        "2026-08-19T19:30:00Z"));


        ExobiologyOccurrenceContext context =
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
                    "Fonticulua Lapida");
    }
}