using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class TubusRosariumOccurrenceRulesTests
{
    private const long CommanderSystemAddress =
        84256101090;

    private const int CommanderBodyId =
        30;

    private const double StandardGravityMetersPerSecondSquared =
        9.80665;


    [Fact]
    public void Rosarium_CarriesFieldCorroboratedConservativePartialPath()
    {
        ExobiologyOccurrenceRule rule =
            Rule();


        Assert.Equal(
            "$Codex_Ent_Tubus_04",
            rule.SpeciesId);

        Assert.Equal(
            "Tubus Rosarium",
            rule.SpeciesName);

        Assert.Equal(
            ExobiologyGenus.Tubus,
            rule.Genus);

        Assert.Equal(
            ExobiologyOccurrenceConfidence.FieldCorroborated,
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
                "Ammonia"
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
            160.0,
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
            0.15,
            gravity.Maximum);

        Assert.True(
            gravity.MaximumInclusive);


        Assert.Null(
            path.SurfacePressurePa);

        Assert.Equal(
            ExobiologyVolcanismRequirement.Unspecified,
            path.VolcanismRequirement);

        Assert.Empty(
            path.GalacticRegionIds);

        Assert.Empty(
            path.ExcludedGalacticRegionIds);


        Assert.Equal(
            "Deep Space Network + Canonn Research + EDMC-BioScan + Commander Frontier journals",
            path.ProvenanceSource);


        string provenance =
            Assert.IsType<string>(
                path.ProvenanceNotes);

        Assert.Contains(
            "Wregoe LY-H c26-0",
            provenance);

        Assert.Contains(
            "84256101090",
            provenance);

        Assert.Contains(
            "BodyID 30",
            provenance);

        Assert.Contains(
            "162.611588 K",
            provenance);

        Assert.Contains(
            "0.140899798 g",
            provenance);

        Assert.Contains(
            "160 K",
            provenance);

        Assert.Contains(
            "0.153 g",
            provenance);

        Assert.Contains(
            "not promoted",
            provenance);


        ExobiologyValueEntry value =
            Assert.IsType<ExobiologyValueEntry>(
                ExobiologyValueCatalogue.Find(
                    rule.SpeciesId));

        Assert.Equal(
            "Tubus Rosarium",
            value.SpeciesName);

        Assert.Equal(
            2_637_500,
            value.BaseValue);


        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Tubus));
    }


    [Fact]
    public void Rosarium_CommanderFrontierFieldBody_IsEligible()
    {
        BodyEnvironmentFacts body =
            Body(
                temperatureK:
                    162.611588,
                gravityG:
                    0.140899798,
                pressurePa:
                    122.718399,
                systemAddress:
                    CommanderSystemAddress,
                bodyId:
                    CommanderBodyId,
                bodyName:
                    "Wregoe LY-H c26-0 4 d");


        ExobiologyOccurrenceMatch match =
            Match(
                body);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(
            match.MissingFacts);

        Assert.Equal(
            ExobiologyOccurrenceConfidence.FieldCorroborated,
            match.Rule.Confidence);
    }


    [Fact]
    public void Rosarium_ExactlyOneHundredSixtyK_RemainsIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    temperatureK:
                        160.0));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Rosarium_JustAboveOneHundredSixtyK_IsEligible()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    temperatureK:
                        160.0001));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Rosarium_HasNoRepresentedUpperTemperatureCeiling()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    temperatureK:
                        500.0));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Rosarium_AtPointOneFiveG_IsEligible()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    gravityG:
                        0.15));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Rosarium_AbovePointOneFiveG_RemainsIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    gravityG:
                        0.153));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Rosarium_HighMetalContentBody_RemainsIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    planetClass:
                        "High metal content body"));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Rosarium_CarbonDioxideAtmosphere_RemainsIndeterminate()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    atmosphereType:
                        "CarbonDioxide"));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Theory]
    [InlineData("")]
    [InlineData("Minor Water Geysers")]
    public void Rosarium_Volcanism_IsNotMandatory(
        string volcanism)
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    volcanism:
                        volcanism));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Rosarium_Pressure_IsNotMandatory()
    {
        ExobiologyOccurrenceMatch match =
            Match(
                Body(
                    pressurePa:
                        null));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Rosarium_HasNoRepresentedGalacticRegionRestriction()
    {
        BodyEnvironmentFacts body =
            Body();


        ExobiologyOccurrenceContext context =
            new ExobiologyOccurrenceContext(
                Body:
                    body,
                GalacticRegion:
                    new GalacticRegion(
                        SystemAddress:
                            body.Key.SystemAddress,
                        RegionId:
                            30,
                        RegionName:
                            "Perseus Arm"));


        ExobiologyOccurrenceMatch match =
            Assert.Single(
                ExobiologyOccurrenceCatalogue.Evaluate(
                    context,
                    ExobiologyGenus.Tubus),
                candidate =>
                    candidate.Rule.SpeciesName ==
                    "Tubus Rosarium");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Rosarium_MissingTemperatureKnowledge_IsExplicitlyIndeterminate()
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


    [Fact]
    public void Rosarium_MissingAtmosphereKnowledge_IsExplicitlyIndeterminate()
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
            nameof(
                BodyEnvironmentFacts.AtmosphereType),
            match.MissingFacts);
    }


    [Fact]
    public void TubusCoverage_RemainsPartial_WithFiveSpeciesRepresented()
    {
        ExobiologyOccurrenceRule[] rules =
            ExobiologyOccurrenceCatalogue.All
                .Where(
                    rule =>
                        rule.Genus ==
                        ExobiologyGenus.Tubus)
                .OrderBy(
                    rule =>
                        rule.SpeciesId,
                    StringComparer.Ordinal)
                .ToArray();


        Assert.Equal(
            5,
            rules.Length);

        Assert.Equal(
            new[]
            {
                "Tubus Cavas",
                "Tubus Compagibus",
                "Tubus Conifer",
                "Tubus Rosarium",
                "Tubus Sororibus"
            },
            rules
                .Select(
                    rule =>
                        rule.SpeciesName)
                .OrderBy(
                    name =>
                        name,
                    StringComparer.Ordinal)
                .ToArray());

        Assert.All(
            rules,
            rule =>
                Assert.Equal(
                    ExobiologyOccurrenceCoverage.Partial,
                    rule.Coverage));

        // Representation completeness is not epistemic completeness.
        //
        // All five Tubus species are represented after Compagibus, but
        // every rule remains Partial and no separate evidence decision has
        // promoted Tubus into CompleteGenusCoverage.

        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Tubus));
    }


    private static ExobiologyOccurrenceRule Rule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                "Tubus Rosarium");
    }


    private static ExobiologyOccurrenceMatch Match(
        BodyEnvironmentFacts body)
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.Evaluate(
                body,
                ExobiologyGenus.Tubus),
            match =>
                match.Rule.SpeciesName ==
                "Tubus Rosarium");
    }


    private static BodyEnvironmentFacts Body(
        string planetClass = "Rocky body",
        string? atmosphereType = "Ammonia",
        double? temperatureK = 170.0,
        double? gravityG = 0.10,
        double? pressurePa = 100.0,
        string volcanism = "",
        long systemAddress = CommanderSystemAddress,
        int bodyId = CommanderBodyId,
        string bodyName = "Tubus Rosarium synthetic body")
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
                0.004864,
            Radius:
                1_184_483.75,
            LatestObservedAtUtc:
                DateTimeOffset.Parse(
                    "2026-08-12T17:34:10Z"));
    }
}
