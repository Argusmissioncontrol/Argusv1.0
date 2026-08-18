using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class AleoidaGravisOccurrenceRulesTests
{
    private const double StandardGravityMetersPerSecondSquared =
        9.80665;


    [Fact]
    public void Gravis_CarriesConservativePathAndExplicitTemperatureDisagreement()
    {
        ExobiologyOccurrenceRule rule =
            Rule();


        Assert.Equal(
            "$Codex_Ent_Aleoids_05",
            rule.SpeciesId);

        Assert.Equal(
            "Aleoida Gravis",
            rule.SpeciesName);

        Assert.Equal(
            ExobiologyGenus.Aleoida,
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
                "CarbonDioxide"
            },
            path.AtmosphereTypes);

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

        Assert.Equal(
            190.0,
            temperature.Minimum);

        Assert.True(
            temperature.MinimumInclusive);

        Assert.Equal(
            195.0,
            temperature.Maximum);

        Assert.True(
            temperature.MaximumInclusive);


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


        Assert.Equal(
            "Deep Space Network + Canonn Research + EDMC-BioScan",
            path.ProvenanceSource);

        Assert.Equal(
            "DSN researched 2026-08-12; CODEX-01 audit 2026-08-17",
            path.ProvenanceVersionOrDate);


        string provenanceNotes =
            Assert.IsType<string>(
                path.ProvenanceNotes);

        Assert.Contains(
            "197 K",
            provenanceNotes);

        Assert.Contains(
            "not promoted",
            provenanceNotes);

        Assert.Contains(
            "disagreement",
            provenanceNotes);


        ExobiologyValueEntry value =
            Assert.IsType<ExobiologyValueEntry>(
                ExobiologyValueCatalogue.Find(
                    rule.SpeciesId));

        Assert.Equal(
            "Aleoida Gravis",
            value.SpeciesName);

        Assert.Equal(
            12_934_900,
            value.BaseValue);


        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Aleoida));
    }


    [Fact]
    public void Gravis_RockyCarbonDioxideMidBand_IsEligible()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    planetClass:
                        "Rocky body"));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Gravis_HighMetalContentCarbonDioxideMidBand_IsEligible()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    planetClass:
                        "High metal content body"));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Theory]
    [InlineData(190.0)]
    [InlineData(195.0)]
    public void Gravis_RepresentedDsnTemperatureBoundaries_AreEligible(
        double temperatureK)
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    temperatureK:
                        temperatureK));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);
    }


    [Theory]
    [InlineData(189.99)]
    [InlineData(197.0)]
    public void Gravis_OutsideConservativeDsnBand_RemainsIndeterminate(
        double temperatureK)
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    temperatureK:
                        temperatureK));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Gravis_CarbonDioxideRich_IsNotSilentlyInvented()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    atmosphereType:
                        "CarbonDioxideRich"));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Gravis_AtPointTwoSevenG_RemainsIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    gravityG:
                        0.27));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Gravis_MissingTemperature_RemainsIndeterminateWithMissingFact()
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
            nameof(
                BodyEnvironmentFacts.SurfaceTemperature),
            match.MissingFacts);
    }


    private static ExobiologyOccurrenceRule Rule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                "Aleoida Gravis");
    }


    private static ExobiologyOccurrenceMatch Match(
        BodyEnvironmentFacts body)
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.Evaluate(
                body,
                ExobiologyGenus.Aleoida),
            match =>
                match.Rule.SpeciesName ==
                "Aleoida Gravis");
    }


    private static BodyEnvironmentFacts Body(
        string planetClass = "Rocky body",
        string? atmosphereType = "CarbonDioxide",
        double? temperatureK = 192.0,
        double? gravityG = 0.20)
    {
        return new BodyEnvironmentFacts(
            Key:
                new BodyEnvironmentKey(
                    990000000105,
                    5),
            BodyName:
                "Synthetic Aleoida Gravis test body",
            PlanetClass:
                planetClass,
            Atmosphere:
                atmosphereType is null
                    ? null
                    : $"thin {atmosphereType} atmosphere",
            AtmosphereType:
                atmosphereType,
            AtmosphereComposition:
                null,
            Volcanism:
                string.Empty,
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
                    "2026-08-18T22:55:00Z"));
    }
}