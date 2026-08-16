using Argus.Core;

namespace Argus.Core.Tests;


/// <summary>
/// BSR-06 factual foundation.
///
/// HistoricalTraversalKnowledge retains authoritative historical traversal
/// observations reconstructed from Frontier journal chronology.
///
/// A retained observation means:
///
///     ARGUS observed this traversal historically.
///
/// It does NOT mean:
///
///     the reverse direction was observed;
///     the leg is currently executable;
///     the leg is recommended;
///     ARGUS has navigation authority.
///
/// SystemPositionKnowledge remains the coordinate owner.
///
/// Missing provenance remains Unknown rather than being invented.
/// </summary>
public sealed class HistoricalTraversalKnowledgeTests
{
    [Fact]
    public void Observe_LocationThenFsdJump_RecordsDirectedHistoricalTraversal()
    {
        var knowledge =
            new HistoricalTraversalKnowledge();


        knowledge.Observe(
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
                    18.25,
                    taxi: false,
                    multicrew: false)
            });


        HistoricalTraversalFact traversal =
            Assert.Single(
                knowledge.Traversals);


        Assert.Equal(
            100,
            traversal.FromSystemAddress);

        Assert.Equal(
            200,
            traversal.ToSystemAddress);

        Assert.Equal(
            18.25,
            traversal.JumpDistanceLy);

        Assert.False(
            traversal.Taxi);

        Assert.False(
            traversal.Multicrew);

        Assert.Null(
            traversal.ReportedBoostUsed);

        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-08-16T01:01:00Z"),
            traversal.ObservedAtUtc);
    }


    [Fact]
    public void Observe_PreviousFsdJumpBecomesNextOriginAnchor()
    {
        var knowledge =
            new HistoricalTraversalKnowledge();


        knowledge.Observe(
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
                    18.25),

                FsdJump(
                    "2026-08-16T01:02:00Z",
                    300,
                    "Gamma",
                    12.5)
            });


        Assert.Equal(
            2,
            knowledge.Traversals.Count);

        Assert.Contains(
            knowledge.Traversals,
            traversal =>
                traversal.FromSystemAddress == 100 &&
                traversal.ToSystemAddress == 200);

        Assert.Contains(
            knowledge.Traversals,
            traversal =>
                traversal.FromSystemAddress == 200 &&
                traversal.ToSystemAddress == 300);
    }


    [Fact]
    public void Observe_ReplayingSameEvidenceDoesNotDuplicateTraversal()
    {
        var knowledge =
            new HistoricalTraversalKnowledge();

        string[] history =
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
        };


        knowledge.Observe(
            history);

        knowledge.Observe(
            history);


        Assert.Single(
            knowledge.Traversals);
    }


    [Fact]
    public void Observe_RepeatedSameDirectedEdgeAtDifferentTimesRetainsBothObservations()
    {
        var knowledge =
            new HistoricalTraversalKnowledge();


        knowledge.Observe(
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
                    18.25),

                Location(
                    "2026-08-16T02:00:00Z",
                    100,
                    "Alpha"),

                FsdJump(
                    "2026-08-16T02:01:00Z",
                    200,
                    "Beta",
                    18.25)
            });


        Assert.Equal(
            2,
            knowledge.Traversals.Count);

        Assert.Equal(
            2,
            knowledge.Traversals.Count(
                traversal =>
                    traversal.FromSystemAddress == 100 &&
                    traversal.ToSystemAddress == 200));
    }


    [Fact]
    public void Observe_OneWayTraversalDoesNotInventReverseTraversal()
    {
        var knowledge =
            new HistoricalTraversalKnowledge();


        knowledge.Observe(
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


        Assert.Contains(
            knowledge.Traversals,
            traversal =>
                traversal.FromSystemAddress == 100 &&
                traversal.ToSystemAddress == 200);

        Assert.DoesNotContain(
            knowledge.Traversals,
            traversal =>
                traversal.FromSystemAddress == 200 &&
                traversal.ToSystemAddress == 100);
    }


    [Fact]
    public void Observe_BoostUsedIsPreservedWhenFrontierProvidesIt()
    {
        var knowledge =
            new HistoricalTraversalKnowledge();


        knowledge.Observe(
            new[]
            {
                Location(
                    "2026-08-15T03:20:00Z",
                    100,
                    "Origin"),

                FsdJump(
                    "2026-08-15T03:28:03Z",
                    84121555706,
                    "HIP 64317",
                    156.417,
                    taxi: false,
                    multicrew: false,
                    boostUsed: 4.0)
            });


        HistoricalTraversalFact traversal =
            Assert.Single(
                knowledge.Traversals);


        Assert.Equal(
            156.417,
            traversal.JumpDistanceLy);

        Assert.Equal(
            4.0,
            traversal.ReportedBoostUsed);
    }


    [Fact]
    public void Observe_MissingBoostUsedRemainsUnknown()
    {
        var knowledge =
            new HistoricalTraversalKnowledge();


        knowledge.Observe(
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


        Assert.Null(
            Assert.Single(
                knowledge.Traversals)
                .ReportedBoostUsed);
    }


    [Fact]
    public void Observe_TaxiAndMulticrewProvenanceArePreserved()
    {
        var knowledge =
            new HistoricalTraversalKnowledge();


        knowledge.Observe(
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
                    18.25,
                    taxi: true,
                    multicrew: true)
            });


        HistoricalTraversalFact traversal =
            Assert.Single(
                knowledge.Traversals);


        Assert.True(
            traversal.Taxi);

        Assert.True(
            traversal.Multicrew);
    }


    [Fact]
    public void Observe_MissingTaxiAndMulticrewRemainUnknown()
    {
        var knowledge =
            new HistoricalTraversalKnowledge();


        knowledge.Observe(
            new[]
            {
                Location(
                    "2026-08-16T01:00:00Z",
                    100,
                    "Alpha"),

                FsdJumpWithoutTransitProvenance(
                    "2026-08-16T01:01:00Z",
                    200,
                    "Beta",
                    18.25)
            });


        HistoricalTraversalFact traversal =
            Assert.Single(
                knowledge.Traversals);


        Assert.Null(
            traversal.Taxi);

        Assert.Null(
            traversal.Multicrew);
    }


    [Fact]
    public void Observe_FileheaderBreaksOriginContinuity()
    {
        AssertLifecycleResetBreaksContinuity(
            """
            {
              "timestamp":"2026-08-16T01:00:30Z",
              "event":"Fileheader",
              "part":1,
              "language":"English/UK",
              "Odyssey":true
            }
            """);
    }


    [Fact]
    public void Observe_LoadGameBreaksOriginContinuity()
    {
        AssertLifecycleResetBreaksContinuity(
            """
            {
              "timestamp":"2026-08-16T01:00:30Z",
              "event":"LoadGame",
              "Commander":"Test"
            }
            """);
    }


    [Fact]
    public void Observe_DiedBreaksOriginContinuity()
    {
        AssertLifecycleResetBreaksContinuity(
            """
            {
              "timestamp":"2026-08-16T01:00:30Z",
              "event":"Died"
            }
            """);
    }


    [Fact]
    public void Observe_ResurrectBreaksOriginContinuity()
    {
        AssertLifecycleResetBreaksContinuity(
            """
            {
              "timestamp":"2026-08-16T01:00:30Z",
              "event":"Resurrect"
            }
            """);
    }


    [Fact]
    public void Observe_ShutdownBreaksOriginContinuity()
    {
        AssertLifecycleResetBreaksContinuity(
            """
            {
              "timestamp":"2026-08-16T01:00:30Z",
              "event":"Shutdown"
            }
            """);
    }


    [Fact]
    public void Observe_CarrierJumpBreaksOriginContinuity()
    {
        AssertLifecycleResetBreaksContinuity(
            """
            {
              "timestamp":"2026-08-16T01:00:30Z",
              "event":"CarrierJump",
              "StarSystem":"Elsewhere",
              "SystemAddress":999
            }
            """);
    }


    [Fact]
    public void Observe_UnknownOriginFsdJumpDoesNotCreateEdgeButAnchorsDestination()
    {
        var knowledge =
            new HistoricalTraversalKnowledge();


        knowledge.Observe(
            new[]
            {
                FsdJump(
                    "2026-08-16T01:01:00Z",
                    200,
                    "Beta",
                    18.25),

                FsdJump(
                    "2026-08-16T01:02:00Z",
                    300,
                    "Gamma",
                    12.5)
            });


        HistoricalTraversalFact traversal =
            Assert.Single(
                knowledge.Traversals);


        Assert.Equal(
            200,
            traversal.FromSystemAddress);

        Assert.Equal(
            300,
            traversal.ToSystemAddress);
    }


    [Fact]
    public void Observe_IncompleteFsdJumpDoesNotInventTraversal()
    {
        var knowledge =
            new HistoricalTraversalKnowledge();


        knowledge.Observe(
            new[]
            {
                Location(
                    "2026-08-16T01:00:00Z",
                    100,
                    "Alpha"),

                """
                {
                  "timestamp":"2026-08-16T01:01:00Z",
                  "event":"FSDJump",
                  "Taxi":false,
                  "Multicrew":false,
                  "StarSystem":"Beta",
                  "SystemAddress":200
                }
                """,

                "{ not valid json }"
            });


        Assert.Empty(
            knowledge.Traversals);
    }


    private static void AssertLifecycleResetBreaksContinuity(
        string resetEvent)
    {
        var knowledge =
            new HistoricalTraversalKnowledge();


        knowledge.Observe(
            new[]
            {
                Location(
                    "2026-08-16T01:00:00Z",
                    100,
                    "Alpha"),

                resetEvent,

                FsdJump(
                    "2026-08-16T01:01:00Z",
                    200,
                    "Beta",
                    18.25)
            });


        Assert.Empty(
            knowledge.Traversals);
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
        double jumpDistanceLy,
        bool taxi = false,
        bool multicrew = false,
        double? boostUsed = null)
    {
        string boostFragment =
            boostUsed.HasValue
                ? $""","BoostUsed":{boostUsed.Value.ToString(
                    System.Globalization.CultureInfo.InvariantCulture)}"""
                : string.Empty;


        return
            $$"""
            {
              "timestamp":"{{timestamp}}",
              "event":"FSDJump",
              "Taxi":{{taxi.ToString().ToLowerInvariant()}},
              "Multicrew":{{multicrew.ToString().ToLowerInvariant()}},
              "StarSystem":"{{systemName}}",
              "SystemAddress":{{systemAddress}},
              "StarPos":[4.0,5.0,6.0],
              "JumpDist":{{jumpDistanceLy.ToString(
                  System.Globalization.CultureInfo.InvariantCulture)}}{{boostFragment}}
            }
            """;
    }


    private static string FsdJumpWithoutTransitProvenance(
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
              "StarSystem":"{{systemName}}",
              "SystemAddress":{{systemAddress}},
              "StarPos":[4.0,5.0,6.0],
              "JumpDist":{{jumpDistanceLy.ToString(
                  System.Globalization.CultureInfo.InvariantCulture)}}
            }
            """;
    }
}