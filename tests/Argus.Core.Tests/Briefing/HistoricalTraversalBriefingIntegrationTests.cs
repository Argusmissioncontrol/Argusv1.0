using Argus.Core;

namespace Argus.Core.Tests;


/// <summary>
/// BSR-06 CommanderBriefingService composition contract.
///
/// HistoricalTraversalKnowledge remains the factual owner.
///
/// CommanderBriefingService composes that owner and may feed it:
///
/// - complete startup journal history; and
/// - overlapping bounded Build(...) journal history.
///
/// Exact replay must remain idempotent.
///
/// Critically, HistoricalTraversalKnowledge must not carry an origin anchor
/// invisibly across separate Observe calls. A later Build batch that starts
/// with an unanchored FSDJump must not fabricate a traversal from the last
/// destination retained during startup recovery.
/// </summary>
public sealed class HistoricalTraversalBriefingIntegrationTests
{
    [Fact]
    public void RecoverHistoricalTraversals_RecoversAuthoritativeHistoricalEdge()
    {
        var service =
            new CommanderBriefingService();


        service.RecoverHistoricalTraversals(
            new[]
            {
                Location(
                    "2026-08-16T01:00:00Z",
                    100,
                    "Alpha"),

                FsdJump(
                    "2026-08-16T01:01:00Z",
                    200,
                    "Beta",
                    18.25)
            });


        HistoricalTraversalFact traversal =
            Assert.Single(
                service
                    .HistoricalTraversals
                    .Traversals);


        Assert.Equal(
            100,
            traversal.FromSystemAddress);

        Assert.Equal(
            200,
            traversal.ToSystemAddress);
    }


    [Fact]
    public void Build_ObservesHistoricalTraversalIntoComposedKnowledge()
    {
        var service =
            new CommanderBriefingService();


        service.Build(
            new[]
            {
                Fileheader(
                    "2026-08-16T01:00:00Z"),

                LoadGame(
                    "2026-08-16T01:00:10Z"),

                Location(
                    "2026-08-16T01:00:20Z",
                    100,
                    "Alpha"),

                FsdJump(
                    "2026-08-16T01:01:00Z",
                    200,
                    "Beta",
                    18.25)
            });


        HistoricalTraversalFact traversal =
            Assert.Single(
                service
                    .HistoricalTraversals
                    .Traversals);


        Assert.Equal(
            100,
            traversal.FromSystemAddress);

        Assert.Equal(
            200,
            traversal.ToSystemAddress);
    }


    [Fact]
    public void RecoverThenBuild_OverlappingReplayDoesNotDuplicateTraversal()
    {
        var service =
            new CommanderBriefingService();

        string[] history =
        {
            Fileheader(
                "2026-08-16T01:00:00Z"),

            LoadGame(
                "2026-08-16T01:00:10Z"),

            Location(
                "2026-08-16T01:00:20Z",
                100,
                "Alpha"),

            FsdJump(
                "2026-08-16T01:01:00Z",
                200,
                "Beta",
                18.25)
        };


        service.RecoverHistoricalTraversals(
            history);

        service.Build(
            history);


        Assert.Single(
            service
                .HistoricalTraversals
                .Traversals);
    }


    [Fact]
    public void Build_RepeatedOverlappingReplayRemainsIdempotent()
    {
        var service =
            new CommanderBriefingService();

        string[] history =
        {
            Fileheader(
                "2026-08-16T01:00:00Z"),

            LoadGame(
                "2026-08-16T01:00:10Z"),

            Location(
                "2026-08-16T01:00:20Z",
                100,
                "Alpha"),

            FsdJump(
                "2026-08-16T01:01:00Z",
                200,
                "Beta",
                18.25)
        };


        service.Build(
            history);

        service.Build(
            history);

        service.Build(
            history);


        Assert.Single(
            service
                .HistoricalTraversals
                .Traversals);
    }


    [Fact]
    public void Build_SafeLaterWindowAddsNewTraversalWithoutLosingRecoveredHistory()
    {
        var service =
            new CommanderBriefingService();


        service.RecoverHistoricalTraversals(
            new[]
            {
                Fileheader(
                    "2026-08-16T01:00:00Z"),

                LoadGame(
                    "2026-08-16T01:00:10Z"),

                Location(
                    "2026-08-16T01:00:20Z",
                    100,
                    "Alpha"),

                FsdJump(
                    "2026-08-16T01:01:00Z",
                    200,
                    "Beta",
                    18.25)
            });


        service.Build(
            new[]
            {
                Fileheader(
                    "2026-08-16T02:00:00Z"),

                LoadGame(
                    "2026-08-16T02:00:10Z"),

                Location(
                    "2026-08-16T02:00:20Z",
                    200,
                    "Beta"),

                FsdJump(
                    "2026-08-16T02:01:00Z",
                    300,
                    "Gamma",
                    12.5)
            });


        Assert.Equal(
            2,
            service
                .HistoricalTraversals
                .Traversals
                .Count);

        Assert.Contains(
            service.HistoricalTraversals.Traversals,
            traversal =>
                traversal.FromSystemAddress == 100 &&
                traversal.ToSystemAddress == 200);

        Assert.Contains(
            service.HistoricalTraversals.Traversals,
            traversal =>
                traversal.FromSystemAddress == 200 &&
                traversal.ToSystemAddress == 300);
    }


    [Fact]
    public void Build_UnanchoredLaterBatchDoesNotInventCrossBatchTraversal()
    {
        var service =
            new CommanderBriefingService();


        service.RecoverHistoricalTraversals(
            new[]
            {
                Location(
                    "2026-08-16T01:00:00Z",
                    100,
                    "Alpha"),

                FsdJump(
                    "2026-08-16T01:01:00Z",
                    200,
                    "Beta",
                    18.25)
            });


        // This batch deliberately starts with a completed FSDJump and has no
        // Location anchor.
        //
        // HistoricalTraversalKnowledge must NOT remember "Beta" as an origin
        // merely because a previous Observe call ended there.
        //
        // The first completed jump may establish Gamma as an anchor for the
        // next jump inside THIS batch only.

        service.Build(
            new[]
            {
                FsdJump(
                    "2026-08-16T02:01:00Z",
                    300,
                    "Gamma",
                    20.0),

                FsdJump(
                    "2026-08-16T02:02:00Z",
                    400,
                    "Delta",
                    14.0)
            });


        Assert.Equal(
            2,
            service
                .HistoricalTraversals
                .Traversals
                .Count);

        Assert.Contains(
            service.HistoricalTraversals.Traversals,
            traversal =>
                traversal.FromSystemAddress == 100 &&
                traversal.ToSystemAddress == 200);

        Assert.DoesNotContain(
            service.HistoricalTraversals.Traversals,
            traversal =>
                traversal.FromSystemAddress == 200 &&
                traversal.ToSystemAddress == 300);

        Assert.Contains(
            service.HistoricalTraversals.Traversals,
            traversal =>
                traversal.FromSystemAddress == 300 &&
                traversal.ToSystemAddress == 400);
    }


    private static string Fileheader(
        string timestamp)
    {
        return
            $$"""
            {
              "timestamp":"{{timestamp}}",
              "event":"Fileheader",
              "part":1,
              "language":"English/UK",
              "Odyssey":true
            }
            """;
    }


    private static string LoadGame(
        string timestamp)
    {
        return
            $$"""
            {
              "timestamp":"{{timestamp}}",
              "event":"LoadGame",
              "Commander":"Test Commander"
            }
            """;
    }


    private static string Location(
        string timestamp,
        long systemAddress,
        string systemName)
    {
        return
            $$"""
            {
              "timestamp":"{{timestamp}}",
              "event":"Location",
              "StarSystem":"{{systemName}}",
              "SystemAddress":{{systemAddress}},
              "StarPos":[1.0,2.0,3.0]
            }
            """;
    }


    private static string FsdJump(
        string timestamp,
        long systemAddress,
        string systemName,
        double jumpDistanceLy)
    {
        return
            $$"""
            {
              "timestamp":"{{timestamp}}",
              "event":"FSDJump",
              "Taxi":false,
              "Multicrew":false,
              "StarSystem":"{{systemName}}",
              "SystemAddress":{{systemAddress}},
              "StarPos":[4.0,5.0,6.0],
              "JumpDist":{{jumpDistanceLy.ToString(
                  System.Globalization.CultureInfo.InvariantCulture)}}
            }
            """;
    }
}