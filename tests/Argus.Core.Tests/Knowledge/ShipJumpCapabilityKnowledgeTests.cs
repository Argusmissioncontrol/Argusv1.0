using Argus.Core;

namespace Argus.Core.Tests;


/// <summary>
/// BSR-05.
///
/// Protect the smallest truthful ship jump-capability Knowledge boundary.
///
/// Frontier Loadout establishes the current reported ordinary maximum jump
/// range.
///
/// The latest accepted authoritative Loadout is the relevant capability fact.
///
/// ShipID is retained as Frontier identity metadata for that observation, but
/// ARGUS does not assume a numeric ShipID is a globally unique historical key.
/// Genuine Commander journal history has demonstrated numeric ShipID reuse
/// across different ship types.
///
/// This Knowledge does not infer ordinary capability from:
///
/// - FSDJump history;
/// - neutron / jet-cone boost evidence;
/// - FSD module mathematics;
/// - fuel use;
/// - route feasibility.
///
/// ReportedMaxJumpRangeLy is not guaranteed current reachability.
/// </summary>
public sealed class ShipJumpCapabilityKnowledgeTests
{
    [Fact]
    public void Observe_Loadout_RecordsCurrentReportedCapability()
    {
        var knowledge =
            new ShipJumpCapabilityKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-16T14:41:47Z",
                    "event":"Loadout",
                    "Ship":"mandalay",
                    "ShipID":8,
                    "UnladenMass":313.600006,
                    "CargoCapacity":24,
                    "MaxJumpRange":42.519173
                }
                """
            });


        ShipJumpCapabilityFact? capability =
            knowledge.Current;


        Assert.NotNull(
            capability);

        Assert.Equal(
            8L,
            capability.ShipId);

        Assert.Equal(
            "mandalay",
            capability.ShipType);

        Assert.Equal(
            42.519173,
            capability.ReportedMaxJumpRangeLy);

        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-08-16T14:41:47Z"),
            capability.ObservedAtUtc);

        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-08-16T14:41:47Z"),
            capability.ChangedAtUtc);
    }


    [Fact]
    public void Observe_Loadout_ShipIdZeroIsValid()
    {
        var knowledge =
            new ShipJumpCapabilityKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-07-22T18:20:53Z",
                    "event":"Loadout",
                    "Ship":"sidewinder",
                    "ShipID":0,
                    "MaxJumpRange":13.968152
                }
                """
            });


        Assert.NotNull(
            knowledge.Current);

        Assert.Equal(
            0L,
            knowledge.Current.ShipId);

        Assert.Equal(
            "sidewinder",
            knowledge.Current.ShipType);

        Assert.Equal(
            13.968152,
            knowledge.Current.ReportedMaxJumpRangeLy);
    }


    [Fact]
    public void Observe_ReemittedIdenticalLoadout_AdvancesObservationWithoutChangingMeaning()
    {
        var knowledge =
            new ShipJumpCapabilityKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-16T13:31:05Z",
                    "event":"Loadout",
                    "Ship":"mandalay",
                    "ShipID":8,
                    "MaxJumpRange":42.519173
                }
                """,
                """
                {
                    "timestamp":"2026-08-16T14:41:47Z",
                    "event":"Loadout",
                    "Ship":"mandalay",
                    "ShipID":8,
                    "MaxJumpRange":42.519173
                }
                """
            });


        Assert.NotNull(
            knowledge.Current);

        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-08-16T14:41:47Z"),
            knowledge.Current.ObservedAtUtc);

        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-08-16T13:31:05Z"),
            knowledge.Current.ChangedAtUtc);
    }


    [Fact]
    public void Observe_NewerChangedRange_UpdatesCurrentCapability()
    {
        var knowledge =
            new ShipJumpCapabilityKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-09T04:26:37Z",
                    "event":"Loadout",
                    "Ship":"mandalay",
                    "ShipID":8,
                    "MaxJumpRange":22.263685
                }
                """,
                """
                {
                    "timestamp":"2026-08-09T04:41:41Z",
                    "event":"Loadout",
                    "Ship":"mandalay",
                    "ShipID":8,
                    "MaxJumpRange":37.321342
                }
                """
            });


        Assert.NotNull(
            knowledge.Current);

        Assert.Equal(
            37.321342,
            knowledge.Current.ReportedMaxJumpRangeLy);

        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-08-09T04:41:41Z"),
            knowledge.Current.ObservedAtUtc);

        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-08-09T04:41:41Z"),
            knowledge.Current.ChangedAtUtc);
    }


    [Fact]
    public void Observe_NewerDifferentShip_ReplacesCurrentCapability()
    {
        var knowledge =
            new ShipJumpCapabilityKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-09T04:40:03Z",
                    "event":"Loadout",
                    "Ship":"asp",
                    "ShipID":5,
                    "MaxJumpRange":31.508312
                }
                """,
                """
                {
                    "timestamp":"2026-08-09T04:41:41Z",
                    "event":"Loadout",
                    "Ship":"mandalay",
                    "ShipID":8,
                    "MaxJumpRange":37.321342
                }
                """
            });


        Assert.NotNull(
            knowledge.Current);

        Assert.Equal(
            8L,
            knowledge.Current.ShipId);

        Assert.Equal(
            "mandalay",
            knowledge.Current.ShipType);

        Assert.Equal(
            37.321342,
            knowledge.Current.ReportedMaxJumpRangeLy);

        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-08-09T04:41:41Z"),
            knowledge.Current.ChangedAtUtc);
    }


    [Fact]
    public void Observe_ReusedNumericShipIdWithDifferentShipType_ReplacesCurrentMeaning()
    {
        var knowledge =
            new ShipJumpCapabilityKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-07-25T13:39:37Z",
                    "event":"Loadout",
                    "Ship":"type6",
                    "ShipID":4,
                    "MaxJumpRange":13.378673
                }
                """,
                """
                {
                    "timestamp":"2026-07-25T14:42:48Z",
                    "event":"Loadout",
                    "Ship":"diamondbackxl",
                    "ShipID":4,
                    "MaxJumpRange":17.031055
                }
                """
            });


        Assert.NotNull(
            knowledge.Current);

        Assert.Equal(
            4L,
            knowledge.Current.ShipId);

        Assert.Equal(
            "diamondbackxl",
            knowledge.Current.ShipType);

        Assert.Equal(
            17.031055,
            knowledge.Current.ReportedMaxJumpRangeLy);

        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-07-25T14:42:48Z"),
            knowledge.Current.ChangedAtUtc);
    }


    [Fact]
    public void Observe_StaleLoadout_CannotOverwriteNewerCurrentCapability()
    {
        var knowledge =
            new ShipJumpCapabilityKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-16T14:41:47Z",
                    "event":"Loadout",
                    "Ship":"mandalay",
                    "ShipID":8,
                    "MaxJumpRange":42.519173
                }
                """,
                """
                {
                    "timestamp":"2026-08-09T04:40:03Z",
                    "event":"Loadout",
                    "Ship":"asp",
                    "ShipID":5,
                    "MaxJumpRange":31.508312
                }
                """
            });


        Assert.NotNull(
            knowledge.Current);

        Assert.Equal(
            8L,
            knowledge.Current.ShipId);

        Assert.Equal(
            "mandalay",
            knowledge.Current.ShipType);

        Assert.Equal(
            42.519173,
            knowledge.Current.ReportedMaxJumpRangeLy);

        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-08-16T14:41:47Z"),
            knowledge.Current.ObservedAtUtc);
    }


    [Fact]
    public void Observe_FsdJumpAndJetConeBoost_DoNotCreateOrdinaryRatedCapability()
    {
        var knowledge =
            new ShipJumpCapabilityKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-15T03:21:19Z",
                    "event":"JetConeBoost",
                    "BoostValue":4.000000
                }
                """,
                """
                {
                    "timestamp":"2026-08-15T03:28:03Z",
                    "event":"FSDJump",
                    "StarSystem":"HIP 64317",
                    "JumpDist":156.417,
                    "FuelUsed":5.143560,
                    "FuelLevel":26.356440
                }
                """
            });


        Assert.Null(
            knowledge.Current);
    }


    [Fact]
    public void Observe_NeutronBoostedJump_DoesNotOverwriteOrdinaryLoadoutCapability()
    {
        var knowledge =
            new ShipJumpCapabilityKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-15T02:17:48Z",
                    "event":"Loadout",
                    "Ship":"mandalay",
                    "ShipID":8,
                    "MaxJumpRange":42.519173
                }
                """,
                """
                {
                    "timestamp":"2026-08-15T03:21:19Z",
                    "event":"JetConeBoost",
                    "BoostValue":4.000000
                }
                """,
                """
                {
                    "timestamp":"2026-08-15T03:28:03Z",
                    "event":"FSDJump",
                    "StarSystem":"HIP 64317",
                    "JumpDist":156.417,
                    "FuelUsed":5.143560,
                    "FuelLevel":26.356440
                }
                """
            });


        Assert.NotNull(
            knowledge.Current);

        Assert.Equal(
            42.519173,
            knowledge.Current.ReportedMaxJumpRangeLy);

        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-08-15T02:17:48Z"),
            knowledge.Current.ObservedAtUtc);

        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-08-15T02:17:48Z"),
            knowledge.Current.ChangedAtUtc);
    }


    [Fact]
    public void Observe_LoadoutWithoutShipId_DoesNotInventCapability()
    {
        var knowledge =
            new ShipJumpCapabilityKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-16T14:41:47Z",
                    "event":"Loadout",
                    "Ship":"mandalay",
                    "MaxJumpRange":42.519173
                }
                """
            });


        Assert.Null(
            knowledge.Current);
    }


    [Fact]
    public void Observe_LoadoutWithoutShipType_DoesNotInventCapability()
    {
        var knowledge =
            new ShipJumpCapabilityKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-16T14:41:47Z",
                    "event":"Loadout",
                    "ShipID":8,
                    "MaxJumpRange":42.519173
                }
                """
            });


        Assert.Null(
            knowledge.Current);
    }


    [Fact]
    public void Observe_LoadoutWithoutUsableMaxJumpRange_DoesNotInventCapability()
    {
        var knowledge =
            new ShipJumpCapabilityKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-16T14:41:47Z",
                    "event":"Loadout",
                    "Ship":"mandalay",
                    "ShipID":8
                }
                """,
                """
                {
                    "timestamp":"2026-08-16T14:42:47Z",
                    "event":"Loadout",
                    "Ship":"mandalay",
                    "ShipID":8,
                    "MaxJumpRange":"not-a-number"
                }
                """
            });


        Assert.Null(
            knowledge.Current);
    }


    [Fact]
    public void Observe_UnrelatedJournalEvents_DoNotAlterCurrentCapability()
    {
        var knowledge =
            new ShipJumpCapabilityKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-16T14:41:47Z",
                    "event":"Loadout",
                    "Ship":"mandalay",
                    "ShipID":8,
                    "MaxJumpRange":42.519173
                }
                """
            });


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-16T15:00:00Z",
                    "event":"FSDTarget",
                    "SystemAddress":79230601603
                }
                """,
                """
                {
                    "timestamp":"2026-08-16T15:01:00Z",
                    "event":"FuelScoop",
                    "Scooped":0.5,
                    "Total":31.0
                }
                """
            });


        Assert.NotNull(
            knowledge.Current);

        Assert.Equal(
            42.519173,
            knowledge.Current.ReportedMaxJumpRangeLy);

        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-08-16T14:41:47Z"),
            knowledge.Current.ObservedAtUtc);

        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-08-16T14:41:47Z"),
            knowledge.Current.ChangedAtUtc);
    }
}