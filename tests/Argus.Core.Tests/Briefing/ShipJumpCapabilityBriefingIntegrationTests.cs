using Argus.Core;

namespace Argus.Core.Tests;


/// <summary>
/// BSR-05 runtime composition boundary.
///
/// CommanderBriefingService composes ShipJumpCapabilityKnowledge.
///
/// Full-history recovery and ordinary Build observation must feed the same
/// authoritative Knowledge instance.
///
/// Mission Control remains orchestration only.
///
/// This test suite does not grant:
///
/// - route planning;
/// - neutron-range modelling;
/// - fuel-limited reachability;
/// - Commander-facing communication;
/// - navigation authority.
/// </summary>
public sealed class ShipJumpCapabilityBriefingIntegrationTests
{
    [Fact]
    public void RecoverShipJumpCapability_RecoversLatestAuthoritativeLoadout()
    {
        var service =
            new CommanderBriefingService();


        service.RecoverShipJumpCapability(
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
                    "timestamp":"2026-08-16T14:41:47Z",
                    "event":"Loadout",
                    "Ship":"mandalay",
                    "ShipID":8,
                    "MaxJumpRange":42.519173
                }
                """
            });


        ShipJumpCapabilityFact? capability =
            service.ShipJumpCapability.Current;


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
    }


    [Fact]
    public void Build_ObservesAuthoritativeLoadoutIntoComposedKnowledge()
    {
        var service =
            new CommanderBriefingService();


        service.Build(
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


        ShipJumpCapabilityFact? capability =
            service.ShipJumpCapability.Current;


        Assert.NotNull(
            capability);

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
    public void Build_NewerLoadoutUpdatesRecoveredCapability()
    {
        var service =
            new CommanderBriefingService();


        service.RecoverShipJumpCapability(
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
                """
            });


        service.Build(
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


        ShipJumpCapabilityFact? capability =
            service.ShipJumpCapability.Current;


        Assert.NotNull(
            capability);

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
    public void Build_StaleBoundedHistoryCannotRollBackRecoveredCapability()
    {
        var service =
            new CommanderBriefingService();


        service.RecoverShipJumpCapability(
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


        service.Build(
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
                """
            });


        ShipJumpCapabilityFact? capability =
            service.ShipJumpCapability.Current;


        Assert.NotNull(
            capability);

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
    public void Build_UnrelatedEvidenceDoesNotEraseRecoveredCapability()
    {
        var service =
            new CommanderBriefingService();


        service.RecoverShipJumpCapability(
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


        service.Build(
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


        ShipJumpCapabilityFact? capability =
            service.ShipJumpCapability.Current;


        Assert.NotNull(
            capability);

        Assert.Equal(
            42.519173,
            capability.ReportedMaxJumpRangeLy);

        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-08-16T14:41:47Z"),
            capability.ObservedAtUtc);
    }
}