using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Understanding;
using Xunit;

namespace Argus.Core.Tests.Cognition.Understanding;

/// <summary>
/// FM-032:
///
/// Protects the certainty transition:
///
/// fresh ScanOrganic:Log
///     ->
/// exact species confirmed
///     +
/// exact specialist catalogue base value when known
///
/// Later Sample / Analyse events must not manufacture repeated confirmation.
/// </summary>
public sealed class ConfirmedBiologicalSpeciesValueResolverTests
{
    private static readonly DateTimeOffset Start =
        DateTimeOffset.Parse(
            "2026-08-11T21:00:00Z");


    [Fact]
    public void Resolve_KnownHighValueLog_ReturnsExactCatalogueValue()
    {
        var resolver =
            new ConfirmedBiologicalSpeciesValueResolver();


        ConfirmedBiologicalSpeciesValueUnderstanding result =
            Assert.IsType<
                ConfirmedBiologicalSpeciesValueUnderstanding>(
                resolver.Resolve(
                    new[]
                    {
                        ObservationOf(
                            """
                            {
                                "event":"ScanOrganic",
                                "ScanType":"Log",
                                "Species":"$Codex_Ent_Stratum_07_Name;",
                                "Species_Localised":"Stratum Tectonicas"
                            }
                            """)
                    }));


        Assert.Equal(
            "$Codex_Ent_Stratum_07_Name;",
            result.SpeciesId);

        Assert.Equal(
            "Stratum Tectonicas",
            result.SpeciesName);

        Assert.Equal(
            "Stratum Tectonicas",
            result.CatalogueSpeciesName);

        Assert.Equal(
            19_010_800,
            result.CatalogueBaseValue);

        Assert.True(
            result.HasKnownCatalogueValue);
    }


    [Fact]
    public void Resolve_KnownOrdinaryValueLog_StillReturnsExactCatalogueTruth()
    {
        var resolver =
            new ConfirmedBiologicalSpeciesValueResolver();


        ConfirmedBiologicalSpeciesValueUnderstanding result =
            Assert.IsType<
                ConfirmedBiologicalSpeciesValueUnderstanding>(
                resolver.Resolve(
                    new[]
                    {
                        ObservationOf(
                            """
                            {
                                "event":"ScanOrganic",
                                "ScanType":"Log",
                                "Species":"$Codex_Ent_Bacterial_01_Name;",
                                "Species_Localised":"Bacterium Aurasus"
                            }
                            """)
                    }));


        Assert.Equal(
            1_000_000,
            result.CatalogueBaseValue);

        Assert.True(
            result.HasKnownCatalogueValue);
    }


    [Fact]
    public void Resolve_UnknownCatalogueSpecies_PreservesConfirmationWithoutInventingValue()
    {
        var resolver =
            new ConfirmedBiologicalSpeciesValueResolver();


        ConfirmedBiologicalSpeciesValueUnderstanding result =
            Assert.IsType<
                ConfirmedBiologicalSpeciesValueUnderstanding>(
                resolver.Resolve(
                    new[]
                    {
                        ObservationOf(
                            """
                            {
                                "event":"ScanOrganic",
                                "ScanType":"Log",
                                "Species":"$Codex_Ent_Future_Space_Cabbage_Name;",
                                "Species_Localised":"Future Space Cabbage"
                            }
                            """)
                    }));


        Assert.Equal(
            "$Codex_Ent_Future_Space_Cabbage_Name;",
            result.SpeciesId);

        Assert.Equal(
            "Future Space Cabbage",
            result.SpeciesName);

        Assert.Null(
            result.CatalogueSpeciesName);

        Assert.Null(
            result.CatalogueBaseValue);

        Assert.False(
            result.HasKnownCatalogueValue);
    }


    [Theory]
    [InlineData("Sample")]
    [InlineData("Analyse")]
    public void Resolve_LaterSamplingStage_DoesNotRepeatSpeciesConfirmation(
        string scanType)
    {
        var resolver =
            new ConfirmedBiologicalSpeciesValueResolver();


        ConfirmedBiologicalSpeciesValueUnderstanding? result =
            resolver.Resolve(
                new[]
                {
                    ObservationOf(
                        $$"""
                        {
                            "event":"ScanOrganic",
                            "ScanType":"{{scanType}}",
                            "Species":"$Codex_Ent_Stratum_07_Name;",
                            "Species_Localised":"Stratum Tectonicas"
                        }
                        """)
                });


        Assert.Null(
            result);
    }


    [Fact]
    public void Resolve_MultipleFreshLogs_ReturnsNewestConfirmation()
    {
        var resolver =
            new ConfirmedBiologicalSpeciesValueResolver();


        ConfirmedBiologicalSpeciesValueUnderstanding result =
            Assert.IsType<
                ConfirmedBiologicalSpeciesValueUnderstanding>(
                resolver.Resolve(
                    new[]
                    {
                        ObservationOf(
                            """
                            {
                                "event":"ScanOrganic",
                                "ScanType":"Log",
                                "Species":"$Codex_Ent_Bacterial_01_Name;",
                                "Species_Localised":"Bacterium Aurasus"
                            }
                            """,
                            Start),

                        ObservationOf(
                            """
                            {
                                "event":"ScanOrganic",
                                "ScanType":"Log",
                                "Species":"$Codex_Ent_Stratum_07_Name;",
                                "Species_Localised":"Stratum Tectonicas"
                            }
                            """,
                            Start.AddSeconds(
                                10))
                    }));


        Assert.Equal(
            "$Codex_Ent_Stratum_07_Name;",
            result.SpeciesId);

        Assert.Equal(
            Start.AddSeconds(
                10),
            result.ObservedAtUtc);
    }


    [Fact]
    public void Resolve_MissingRawSpeciesIdentity_CannotInventExactValue()
    {
        var resolver =
            new ConfirmedBiologicalSpeciesValueResolver();


        ConfirmedBiologicalSpeciesValueUnderstanding? result =
            resolver.Resolve(
                new[]
                {
                    ObservationOf(
                        """
                        {
                            "event":"ScanOrganic",
                            "ScanType":"Log",
                            "Species_Localised":"Stratum Tectonicas"
                        }
                        """)
                });


        Assert.Null(
            result);
    }


    private static Observation ObservationOf(
        string rawData,
        DateTimeOffset? timestamp =
            null)
    {
        return new Observation(
            EventName:
                "ScanOrganic",
            Timestamp:
                timestamp ?? Start,
            RawData:
                rawData);
    }
}
