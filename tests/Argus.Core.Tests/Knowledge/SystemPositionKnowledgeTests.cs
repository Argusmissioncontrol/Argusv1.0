using Argus.Core;

namespace Argus.Core.Tests.Knowledge;

/// <summary>
/// BSR-04 spatial World Knowledge foundation.
///
/// These tests prove authoritative Frontier system-position truth only.
///
/// They do not:
///
/// - rank Biological Sweep candidates;
/// - calculate routes or jump counts;
/// - use ship range or fuel state;
/// - grant navigation authority;
/// - copy coordinates into Biological Sweep Memory.
/// </summary>
public sealed class SystemPositionKnowledgeTests
{
    [Fact]
    public void Observe_LocationWithStarPos_EstablishesSystemPosition()
    {
        var knowledge =
            new SystemPositionKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-16T14:41:47Z",
                    "event":"Location",
                    "StarSystem":"Praea Euq UC-J b0",
                    "SystemAddress":673373496833,
                    "StarPos":[177.28125,935.375,220.28125]
                }
                """
            });


        SystemPositionFact fact =
            Assert.IsType<SystemPositionFact>(
                knowledge.Find(
                    673373496833));


        Assert.Equal(
            673373496833,
            fact.SystemAddress);

        Assert.Equal(
            "Praea Euq UC-J b0",
            fact.SystemName);

        Assert.Equal(
            177.28125,
            fact.X);

        Assert.Equal(
            935.375,
            fact.Y);

        Assert.Equal(
            220.28125,
            fact.Z);

        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-08-16T14:41:47Z"),
            fact.ObservedAtUtc);

        Assert.Equal(
            fact.ObservedAtUtc,
            fact.ChangedAtUtc);
    }


    [Fact]
    public void Observe_FsdJumpWithStarPos_UsesSameSystemPositionFact()
    {
        var knowledge =
            new SystemPositionKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-16T13:00:00Z",
                    "event":"FSDJump",
                    "StarSystem":"Test System",
                    "SystemAddress":123456789,
                    "StarPos":[10.5,-20.25,30.75]
                }
                """
            });


        SystemPositionFact fact =
            Assert.IsType<SystemPositionFact>(
                knowledge.Find(
                    123456789));


        Assert.Equal(
            "Test System",
            fact.SystemName);

        Assert.Equal(
            10.5,
            fact.X);

        Assert.Equal(
            -20.25,
            fact.Y);

        Assert.Equal(
            30.75,
            fact.Z);
    }


    [Fact]
    public void Observe_RepeatedIdenticalPosition_AdvancesObservedButNotChanged()
    {
        var knowledge =
            new SystemPositionKnowledge();


        knowledge.Observe(
            new[]
            {
                Position(
                    timestamp:
                        "2026-08-16T10:00:00Z",
                    systemName:
                        "Test System",
                    x:
                        1,
                    y:
                        2,
                    z:
                        3)
            });


        SystemPositionFact first =
            Assert.IsType<SystemPositionFact>(
                knowledge.Find(
                    42));


        knowledge.Observe(
            new[]
            {
                Position(
                    timestamp:
                        "2026-08-16T11:00:00Z",
                    systemName:
                        "Test System",
                    x:
                        1,
                    y:
                        2,
                    z:
                        3)
            });


        SystemPositionFact repeated =
            Assert.IsType<SystemPositionFact>(
                knowledge.Find(
                    42));


        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-08-16T11:00:00Z"),
            repeated.ObservedAtUtc);

        Assert.Equal(
            first.ChangedAtUtc,
            repeated.ChangedAtUtc);

        Assert.Equal(
            1,
            repeated.X);

        Assert.Equal(
            2,
            repeated.Y);

        Assert.Equal(
            3,
            repeated.Z);
    }


    [Fact]
    public void Observe_OlderEvidence_CannotOverwriteNewerPositionTruth()
    {
        var knowledge =
            new SystemPositionKnowledge();


        knowledge.Observe(
            new[]
            {
                Position(
                    timestamp:
                        "2026-08-16T12:00:00Z",
                    systemName:
                        "Newer Name",
                    x:
                        100,
                    y:
                        200,
                    z:
                        300),

                Position(
                    timestamp:
                        "2026-08-16T11:00:00Z",
                    systemName:
                        "Older Name",
                    x:
                        1,
                    y:
                        2,
                    z:
                        3)
            });


        SystemPositionFact fact =
            Assert.IsType<SystemPositionFact>(
                knowledge.Find(
                    42));


        Assert.Equal(
            "Newer Name",
            fact.SystemName);

        Assert.Equal(
            100,
            fact.X);

        Assert.Equal(
            200,
            fact.Y);

        Assert.Equal(
            300,
            fact.Z);

        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-08-16T12:00:00Z"),
            fact.ObservedAtUtc);

        Assert.Equal(
            fact.ObservedAtUtc,
            fact.ChangedAtUtc);
    }


    [Fact]
    public void Observe_MissingOrMalformedStarPos_DoesNotInventPosition()
    {
        var knowledge =
            new SystemPositionKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-16T12:00:00Z",
                    "event":"Location",
                    "StarSystem":"Missing Coordinates",
                    "SystemAddress":10
                }
                """,

                """
                {
                    "timestamp":"2026-08-16T12:00:00Z",
                    "event":"FSDJump",
                    "StarSystem":"Malformed Coordinates",
                    "SystemAddress":11,
                    "StarPos":[1,2]
                }
                """
            });


        Assert.Null(
            knowledge.Find(
                10));

        Assert.Null(
            knowledge.Find(
                11));
    }


    [Fact]
    public void Observe_UnrelatedEventWithStarPos_IsNotAccepted()
    {
        var knowledge =
            new SystemPositionKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-16T12:00:00Z",
                    "event":"SomeFutureEvent",
                    "StarSystem":"Do Not Accept",
                    "SystemAddress":99,
                    "StarPos":[1,2,3]
                }
                """
            });


        Assert.Null(
            knowledge.Find(
                99));
    }


    private static string Position(
        string timestamp,
        string systemName,
        double x,
        double y,
        double z)
    {
        return
            $$"""
            {
                "timestamp":"{{timestamp}}",
                "event":"Location",
                "StarSystem":"{{systemName}}",
                "SystemAddress":42,
                "StarPos":[{{x}},{{y}},{{z}}]
            }
            """;
    }
}