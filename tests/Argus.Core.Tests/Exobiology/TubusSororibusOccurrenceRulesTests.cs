using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class TubusSororibusOccurrenceRulesTests
{
    private const double StandardGravityMetersPerSecondSquared =
        9.80665;


    [Fact]
    public void Sororibus_CarriesTwoSeparateConservativePartialPaths()
    {
        ExobiologyOccurrenceRule rule =
            Rule();


        Assert.Equal(
            "$Codex_Ent_Tubus_02",
            rule.SpeciesId);

        Assert.Equal(
            "Tubus Sororibus",
            rule.SpeciesName);

        Assert.Equal(
            ExobiologyGenus.Tubus,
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


        Assert.Equal(
            2,
            paths.Count);


        ExobiologyOccurrenceConditionSet ammonia =
            paths.Single(
                path =>
                    path.AtmosphereTypes.SequenceEqual(
                        new[]
                        {
                            "Ammonia"
                        }));


        ExobiologyOccurrenceConditionSet carbonDioxide =
            paths.Single(
                path =>
                    path.AtmosphereTypes.SequenceEqual(
                        new[]
                        {
                            "CarbonDioxide"
                        }));


        foreach (
            ExobiologyOccurrenceConditionSet path in
                new[]
                {
                    ammonia,
                    carbonDioxide
                })
        {
            Assert.Equal(
                new[]
                {
                    "High metal content body"
                },
                path.PlanetClasses);


            ExobiologyNumericConstraint temperature =
                Assert.IsType<ExobiologyNumericConstraint>(
                    path.SurfaceTemperatureK);

            Assert.Equal(
                160.0,
                temperature.Minimum);

            Assert.True(
                temperature.MinimumInclusive);

            Assert.Equal(
                190.0,
                temperature.Maximum);

            Assert.True(
                temperature.MaximumInclusive);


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
        }


        Assert.Equal(
            "Deep Space Network + Canonn Research + EDMC-BioScan + Canonn Bioforge",
            ammonia.ProvenanceSource);

        Assert.Equal(
            "Deep Space Network + Canonn Research + EDMC-BioScan + Canonn Bioforge",
            carbonDioxide.ProvenanceSource);


        string ammoniaNotes =
            Assert.IsType<string>(
                ammonia.ProvenanceNotes);

        string carbonDioxideNotes =
            Assert.IsType<string>(
                carbonDioxide.ProvenanceNotes);


        Assert.Contains(
            "160-177 K",
            ammoniaNotes);

        Assert.Contains(
            "0.152 g",
            ammoniaNotes);

        Assert.Contains(
            "0.0135 atm",
            ammoniaNotes);

        Assert.Contains(
            "not promoted",
            ammoniaNotes);


        Assert.Contains(
            "160-195 K",
            carbonDioxideNotes);

        Assert.Contains(
            "0.152 g",
            carbonDioxideNotes);

        Assert.Contains(
            "no-volcanism",
            carbonDioxideNotes);

        Assert.Contains(
            "not promoted",
            carbonDioxideNotes);


        ExobiologyValueEntry value =
            Assert.IsType<ExobiologyValueEntry>(
                ExobiologyValueCatalogue.Find(
                    rule.SpeciesId));

        Assert.Equal(
            "Tubus Sororibus",
            value.SpeciesName);

        Assert.Equal(
            5_727_600,
            value.BaseValue);


        ExobiologyOccurrenceRule[] tubusRules =
            ExobiologyOccurrenceCatalogue.All
                .Where(
                    candidate =>
                        candidate.Genus ==
                        ExobiologyGenus.Tubus)
                .ToArray();


        Assert.Equal(
            3,
            tubusRules.Length);

        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Tubus));
    }


    [Fact]
    public void Sororibus_HighMetalContentAmmoniaMidBand_IsEligible()
    {
        AssertEligible(
            Body(
                atmosphereType:
                    "Ammonia",
                temperatureK:
                    175.0,
                gravityG:
                    0.10));
    }


    [Fact]
    public void Sororibus_HighMetalContentCarbonDioxideMidBand_IsEligible()
    {
        AssertEligible(
            Body(
                atmosphereType:
                    "CarbonDioxide",
                temperatureK:
                    175.0,
                gravityG:
                    0.10));
    }


    [Fact]
    public void Sororibus_AmmoniaLowerTemperatureBoundary_IsInclusive()
    {
        AssertEligible(
            Body(
                atmosphereType:
                    "Ammonia",
                temperatureK:
                    160.0));
    }


    [Fact]
    public void Sororibus_CarbonDioxideLowerTemperatureBoundary_IsInclusive()
    {
        AssertEligible(
            Body(
                atmosphereType:
                    "CarbonDioxide",
                temperatureK:
                    160.0));
    }


    [Fact]
    public void Sororibus_AmmoniaUpperTemperatureBoundary_IsInclusive()
    {
        AssertEligible(
            Body(
                atmosphereType:
                    "Ammonia",
                temperatureK:
                    190.0));
    }


    [Fact]
    public void Sororibus_CarbonDioxideUpperTemperatureBoundary_IsInclusive()
    {
        AssertEligible(
            Body(
                atmosphereType:
                    "CarbonDioxide",
                temperatureK:
                    190.0));
    }


    [Fact]
    public void Sororibus_AmmoniaBelowConservativeTemperatureBand_RemainsIndeterminate()
    {
        AssertIndeterminate(
            Body(
                atmosphereType:
                    "Ammonia",
                temperatureK:
                    159.99));
    }


    [Fact]
    public void Sororibus_CarbonDioxideBelowConservativeTemperatureBand_RemainsIndeterminate()
    {
        AssertIndeterminate(
            Body(
                atmosphereType:
                    "CarbonDioxide",
                temperatureK:
                    159.99));
    }


    [Fact]
    public void Sororibus_AmmoniaAboveConservativeTemperatureBand_RemainsIndeterminate()
    {
        AssertIndeterminate(
            Body(
                atmosphereType:
                    "Ammonia",
                temperatureK:
                    190.01));
    }


    [Fact]
    public void Sororibus_CarbonDioxideAboveConservativeTemperatureBand_RemainsIndeterminate()
    {
        AssertIndeterminate(
            Body(
                atmosphereType:
                    "CarbonDioxide",
                temperatureK:
                    195.0));
    }


    [Fact]
    public void Sororibus_AmmoniaAtPointOneFiveG_IsEligible()
    {
        AssertEligible(
            Body(
                atmosphereType:
                    "Ammonia",
                gravityG:
                    0.15));
    }


    [Fact]
    public void Sororibus_CarbonDioxideAtPointOneFiveG_IsEligible()
    {
        AssertEligible(
            Body(
                atmosphereType:
                    "CarbonDioxide",
                gravityG:
                    0.15));
    }


    [Fact]
    public void Sororibus_AmmoniaBioScanPointOneFiveTwoG_RemainsIndeterminate()
    {
        AssertIndeterminate(
            Body(
                atmosphereType:
                    "Ammonia",
                gravityG:
                    0.152));
    }


    [Fact]
    public void Sororibus_CarbonDioxideBioScanPointOneFiveTwoG_RemainsIndeterminate()
    {
        AssertIndeterminate(
            Body(
                atmosphereType:
                    "CarbonDioxide",
                gravityG:
                    0.152));
    }


    [Fact]
    public void Sororibus_RockyBody_IsNotSilentlyInvented()
    {
        AssertIndeterminate(
            Body(
                planetClass:
                    "Rocky body",
                atmosphereType:
                    "Ammonia"));
    }


    [Fact]
    public void Sororibus_CarbonDioxideRich_IsNotSilentlyInvented()
    {
        AssertIndeterminate(
            Body(
                atmosphereType:
                    "CarbonDioxideRich"));
    }


    [Fact]
    public void Sororibus_PressureAndVolcanism_AreNotMandatory()
    {
        AssertEligible(
            Body(
                atmosphereType:
                    "Ammonia",
                pressurePa:
                    null,
                volcanism:
                    "Major Water Geysers"));


        AssertEligible(
            Body(
                atmosphereType:
                    "CarbonDioxide",
                pressurePa:
                    null,
                volcanism:
                    "Major Water Geysers"));
    }


    [Fact]
    public void Sororibus_GalacticRegionKnowledge_IsNotRequired()
    {
        BodyEnvironmentFacts body =
            Body(
                atmosphereType:
                    "CarbonDioxide");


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
                    "Tubus Sororibus");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    [Fact]
    public void Sororibus_MissingRequiredFacts_RemainExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch missingAtmosphere =
            Match(
                Body(
                    atmosphereType:
                        null));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            missingAtmosphere.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.AtmosphereType),
            missingAtmosphere.MissingFacts);


        ExobiologyOccurrenceMatch missingTemperature =
            Match(
                Body(
                    temperatureK:
                        null));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            missingTemperature.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.SurfaceTemperature),
            missingTemperature.MissingFacts);


        ExobiologyOccurrenceMatch missingGravity =
            Match(
                Body(
                    gravityG:
                        null));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            missingGravity.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.SurfaceGravity),
            missingGravity.MissingFacts);
    }


    private static ExobiologyOccurrenceRule Rule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                "Tubus Sororibus");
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
                "Tubus Sororibus");
    }


    private static void AssertEligible(
        BodyEnvironmentFacts body)
    {
        ExobiologyOccurrenceMatch match =
            Match(
                body);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    private static void AssertIndeterminate(
        BodyEnvironmentFacts body)
    {
        ExobiologyOccurrenceMatch match =
            Match(
                body);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            match.Status);

        Assert.Empty(
            match.MissingFacts);
    }


    private static BodyEnvironmentFacts Body(
        string planetClass = "High metal content body",
        string? atmosphereType = "Ammonia",
        double? temperatureK = 175.0,
        double? gravityG = 0.10,
        double? pressurePa = 100.0,
        string volcanism = "",
        long systemAddress = 90000000002,
        int bodyId = 2,
        string bodyName = "Tubus Sororibus synthetic body")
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
                0.10,
            Radius:
                3_000_000.0,
            LatestObservedAtUtc:
                DateTimeOffset.Parse(
                    "2026-08-19T20:30:00Z"));
    }
}
