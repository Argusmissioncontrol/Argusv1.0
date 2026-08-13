using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Understanding;
using Xunit;

namespace Argus.Core.Tests.Cognition.Understanding;

// -----------------------------------------------------------------------------
// FM-036.
//
// Protects deterministic interpretation of real FSSSignalDiscovered shapes
// established by the Commander's historical journal mine.
//
// These tests prove semantic classification.
//
// They do not claim that every possible Frontier signal type has been observed,
// nor do they assign behavioural significance or communication policy.
// -----------------------------------------------------------------------------

public sealed class FssSignalResolverTests
{
    private static readonly DateTimeOffset ObservedAt =
        DateTimeOffset.Parse(
            "2026-08-13T20:00:00Z");


    [Theory]
    [InlineData(
        "FleetCarrier",
        "ARGUS TEST K1A-2BC",
        FssSignalDomain.Infrastructure,
        FssSignalKind.FleetCarrier)]
    [InlineData(
        "StationCoriolis",
        "ARGUS Test Station",
        FssSignalDomain.Infrastructure,
        FssSignalKind.Station)]
    [InlineData(
        "StationDodec",
        "ARGUS Test Station",
        FssSignalDomain.Infrastructure,
        FssSignalKind.Station)]
    [InlineData(
        "StationBernalSphere",
        "ARGUS Test Station",
        FssSignalDomain.Infrastructure,
        FssSignalKind.Station)]
    [InlineData(
        "Outpost",
        "ARGUS Test Outpost",
        FssSignalDomain.Infrastructure,
        FssSignalKind.Outpost)]
    [InlineData(
        "Installation",
        "ARGUS Test Installation",
        FssSignalDomain.Infrastructure,
        FssSignalKind.Installation)]
    [InlineData(
        "Megaship",
        "ARGUS Test Megaship",
        FssSignalDomain.Infrastructure,
        FssSignalKind.Megaship)]
    [InlineData(
        "NavBeacon",
        "$MULTIPLAYER_SCENARIO42_TITLE;",
        FssSignalDomain.Infrastructure,
        FssSignalKind.NavBeacon)]
    [InlineData(
        "ResourceExtraction",
        "$MULTIPLAYER_SCENARIO14_TITLE;",
        FssSignalDomain.ActivitySite,
        FssSignalKind.ResourceExtractionSite)]
    [InlineData(
        "Combat",
        "$Warzone_PointRace_Low:#index=2;",
        FssSignalDomain.ActivitySite,
        FssSignalKind.ConflictZone)]
    public void Resolve_KnownNonUssSignal_ClassifiesObservedFamily(
        string signalType,
        string signalName,
        FssSignalDomain expectedDomain,
        FssSignalKind expectedKind)
    {
        var resolver =
            new FssSignalResolver();


        string rawData =
            $$"""
            {
                "event":"FSSSignalDiscovered",
                "SystemAddress":123456789,
                "SignalName":"{{signalName}}",
                "SignalType":"{{signalType}}"
            }
            """;


        FssSignalUnderstanding result =
            Assert.Single(
                resolver.Resolve(
                    new[]
                    {
                        ObservationOf(
                            rawData)
                    }));


        Assert.Equal(
            expectedDomain,
            result.Domain);

        Assert.Equal(
            expectedKind,
            result.Kind);

        Assert.Equal(
            signalType,
            result.SignalType);

        Assert.Equal(
            signalName,
            result.SignalName);

        Assert.Equal(
            123456789,
            result.SystemAddress);
    }


    [Theory]
    [InlineData(
        "$USS_DistressCall;",
        "$USS_Type_DistressSignal;",
        FssSignalKind.DistressCall)]
    [InlineData(
        "$USS_DegradedEmissions;",
        "$USS_Type_Salvage;",
        FssSignalKind.DegradedEmissions)]
    [InlineData(
        "$USS_HighGradeEmissions;",
        "$USS_Type_ValuableSalvage;",
        FssSignalKind.EncodedEmissions)]
    [InlineData(
        "$USS_HighGradeEmissions;",
        "$USS_Type_VeryValuableSalvage;",
        FssSignalKind.HighGradeEmissions)]
    [InlineData(
        "$USS_WeaponsFire;",
        "$USS_Type_WeaponsFire;",
        FssSignalKind.WeaponsFire)]
    [InlineData(
        "$USS_ConvoyDispersalPattern;",
        "$USS_Type_Convoy;",
        FssSignalKind.ConvoyDispersal)]
    [InlineData(
        "$USS_CeremonialComms;",
        "$USS_Type_Ceremonial;",
        FssSignalKind.CeremonialComms)]
    [InlineData(
        "$USS_PowerEmissions;",
        "$USS_Type_PowerEmissions;",
        FssSignalKind.PowerWreckage)]
    [InlineData(
        "$USS_PowerConvoy;",
        "$USS_Type_PowerConvoy;",
        FssSignalKind.PowerConvoy)]
    [InlineData(
        "$USS_PowerWeaponsFire;",
        "$USS_Type_PowerWeaponsFire;",
        FssSignalKind.PowerWeaponsFire)]
    [InlineData(
        "$USS_PowerplayConvoyDistressSignal;",
        "$USS_Type_PowerplayConvoyDistressSignal;",
        FssSignalKind.PowerConvoyDistress)]
    [InlineData(
        "$USS_NonHumanSignalSource;",
        "$USS_Type_NonHuman;",
        FssSignalKind.NonHumanSignal)]
    public void Resolve_KnownUssSubtype_ClassifiesObservedMeaning(
        string signalName,
        string ussType,
        FssSignalKind expectedKind)
    {
        var resolver =
            new FssSignalResolver();


        string rawData =
            $$"""
            {
                "event":"FSSSignalDiscovered",
                "SystemAddress":835094284619,
                "SignalName":"{{signalName}}",
                "SignalName_Localised":"Unidentified signal source",
                "SignalType":"USS",
                "USSType":"{{ussType}}",
                "USSType_Localised":"ARGUS test subtype",
                "ThreatLevel":3,
                "TimeRemaining":879.088196
            }
            """;


        FssSignalUnderstanding result =
            Assert.Single(
                resolver.Resolve(
                    new[]
                    {
                        ObservationOf(
                            rawData)
                    }));


        Assert.Equal(
            FssSignalDomain.TransientUss,
            result.Domain);

        Assert.Equal(
            expectedKind,
            result.Kind);

        Assert.Equal(
            ussType,
            result.UssType);

        Assert.Equal(
            3,
            result.ThreatLevel);

        Assert.Equal(
            879.088196,
            result.TimeRemaining);
    }


    [Fact]
    public void Resolve_EncodedAndHighGrade_UsesUssTypeNotSharedSignalName()
    {
        var resolver =
            new FssSignalResolver();


        const string encoded =
            """
            {
                "event":"FSSSignalDiscovered",
                "SystemAddress":123,
                "SignalName":"$USS_HighGradeEmissions;",
                "SignalType":"USS",
                "USSType":"$USS_Type_ValuableSalvage;",
                "USSType_Localised":"Encoded emissions",
                "ThreatLevel":0
            }
            """;


        const string highGrade =
            """
            {
                "event":"FSSSignalDiscovered",
                "SystemAddress":123,
                "SignalName":"$USS_HighGradeEmissions;",
                "SignalType":"USS",
                "USSType":"$USS_Type_VeryValuableSalvage;",
                "USSType_Localised":"High grade emissions",
                "ThreatLevel":0
            }
            """;


        IReadOnlyList<FssSignalUnderstanding> results =
            resolver.Resolve(
                new[]
                {
                    ObservationOf(
                        encoded,
                        ObservedAt),

                    ObservationOf(
                        highGrade,
                        ObservedAt.AddSeconds(
                            1))
                });


        Assert.Equal(
            2,
            results.Count);

        Assert.Equal(
            FssSignalKind.EncodedEmissions,
            results[0].Kind);

        Assert.Equal(
            FssSignalKind.HighGradeEmissions,
            results[1].Kind);

        Assert.Equal(
            results[0].SignalName,
            results[1].SignalName);
    }


    [Fact]
    public void Resolve_NotableStellarPhenomenon_UsesProvenRawCodexIdentity()
    {
        var resolver =
            new FssSignalResolver();


        FssSignalUnderstanding result =
            Assert.Single(
                resolver.Resolve(
                    new[]
                    {
                        ObservationOf(
                            """
                            {
                                "event":"FSSSignalDiscovered",
                                "SystemAddress":84121817826,
                                "SignalName":"$Fixed_Event_Life_Cloud;",
                                "SignalName_Localised":"Notable stellar phenomena",
                                "SignalType":"Codex"
                            }
                            """)
                    }));


        Assert.Equal(
            FssSignalDomain.Phenomenon,
            result.Domain);

        Assert.Equal(
            FssSignalKind.NotableStellarPhenomenon,
            result.Kind);

        Assert.Equal(
            "$Fixed_Event_Life_Cloud;",
            result.SignalName);
    }


    [Fact]
    public void Resolve_UnknownUssSubtype_PreservesEvidenceWithoutInventingMeaning()
    {
        var resolver =
            new FssSignalResolver();


        FssSignalUnderstanding result =
            Assert.Single(
                resolver.Resolve(
                    new[]
                    {
                        ObservationOf(
                            """
                            {
                                "event":"FSSSignalDiscovered",
                                "SystemAddress":987654321,
                                "SignalName":"$USS_FutureSpaceNonsense;",
                                "SignalName_Localised":"Unidentified signal source",
                                "SignalType":"USS",
                                "USSType":"$USS_Type_FutureSpaceNonsense;",
                                "USSType_Localised":"Future space nonsense",
                                "SpawningState":"",
                                "SpawningFaction":"ARGUS Test Faction",
                                "SpawningPower":"ARGUS Test Power",
                                "OpposingPower":"ARGUS Opposing Power",
                                "ThreatLevel":7,
                                "TimeRemaining":160.677719
                            }
                            """)
                    }));


        Assert.Equal(
            FssSignalDomain.TransientUss,
            result.Domain);

        Assert.Equal(
            FssSignalKind.Unknown,
            result.Kind);

        Assert.Equal(
            "$USS_Type_FutureSpaceNonsense;",
            result.UssType);

        Assert.Equal(
            "",
            result.SpawningState);

        Assert.Equal(
            "ARGUS Test Faction",
            result.SpawningFaction);

        Assert.Equal(
            "ARGUS Test Power",
            result.SpawningPower);

        Assert.Equal(
            "ARGUS Opposing Power",
            result.OpposingPower);

        Assert.Equal(
            7,
            result.ThreatLevel);

        Assert.Equal(
            160.677719,
            result.TimeRemaining);
    }


    [Fact]
    public void Resolve_UnknownSignalType_PreservesRawIdentityAndRemainsUnknown()
    {
        var resolver =
            new FssSignalResolver();


        FssSignalUnderstanding result =
            Assert.Single(
                resolver.Resolve(
                    new[]
                    {
                        ObservationOf(
                            """
                            {
                                "event":"FSSSignalDiscovered",
                                "SystemAddress":123456789,
                                "SignalName":"ARGUS Future Thing",
                                "SignalType":"FutureFrontierSignal"
                            }
                            """)
                    }));


        Assert.Equal(
            FssSignalDomain.Unknown,
            result.Domain);

        Assert.Equal(
            FssSignalKind.Unknown,
            result.Kind);

        Assert.Equal(
            "FutureFrontierSignal",
            result.SignalType);

        Assert.Equal(
            "ARGUS Future Thing",
            result.SignalName);
    }


    [Fact]
    public void Resolve_CombatWithoutProvenWarzoneIdentity_DoesNotInventConflictZone()
    {
        var resolver =
            new FssSignalResolver();


        FssSignalUnderstanding result =
            Assert.Single(
                resolver.Resolve(
                    new[]
                    {
                        ObservationOf(
                            """
                            {
                                "event":"FSSSignalDiscovered",
                                "SystemAddress":123456789,
                                "SignalName":"$Future_Combat_Thing;",
                                "SignalType":"Combat"
                            }
                            """)
                    }));


        Assert.Equal(
            FssSignalDomain.ActivitySite,
            result.Domain);

        Assert.Equal(
            FssSignalKind.Unknown,
            result.Kind);
    }


    [Fact]
    public void Resolve_MalformedFssRawData_PreservesOccurrenceAsUnknown()
    {
        var resolver =
            new FssSignalResolver();


        FssSignalUnderstanding result =
            Assert.Single(
                resolver.Resolve(
                    new[]
                    {
                        new Observation(
                            EventName:
                                "FSSSignalDiscovered",
                            Timestamp:
                                ObservedAt,
                            RawData:
                                "{ this is not json")
                    }));


        Assert.Equal(
            FssSignalDomain.Unknown,
            result.Domain);

        Assert.Equal(
            FssSignalKind.Unknown,
            result.Kind);

        Assert.Equal(
            ObservedAt,
            result.ObservedAtUtc);
    }


    [Fact]
    public void Resolve_NonFssObservation_IsIgnored()
    {
        var resolver =
            new FssSignalResolver();


        IReadOnlyList<FssSignalUnderstanding> results =
            resolver.Resolve(
                new[]
                {
                    ObservationOf(
                        """
                        {
                            "event":"FSDJump",
                            "SystemAddress":123456789
                        }
                        """,
                        eventName:
                            "FSDJump")
                });


        Assert.Empty(
            results);
    }


    private static Observation ObservationOf(
        string rawData,
        DateTimeOffset? timestamp = null,
        string eventName = "FSSSignalDiscovered")
    {
        return new Observation(
            EventName:
                eventName,
            Timestamp:
                timestamp ??
                ObservedAt,
            RawData:
                rawData);
    }
}