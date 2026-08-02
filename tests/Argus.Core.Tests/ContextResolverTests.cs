using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Concepts;
using Xunit;

namespace Argus.Core.Tests;

public class ContextResolverTests
{
    [Fact]
    public void Resolve_OnFootThenEmbarkThenInShip_ReturnsReturnedToShip()
    {
        var previousState =
            new CommanderState();

        previousState.SetStatus(
            CommanderStatus.OnFoot);

        var observation =
            new Observation(
                EventName: "Embark",
                Timestamp: DateTimeOffset.Parse(
                    "2026-07-21T16:09:01Z"),
                RawData:
                    """
                    {
                        "timestamp":"2026-07-21T16:09:01Z",
                        "event":"Embark",
                        "SRV":false
                    }
                    """);

        var currentState =
            new CommanderState();

        currentState.SetStatus(
            CommanderStatus.InShip);

        var resolver =
            new ContextResolver();

        var context =
    resolver.Resolve(
        previousState,
        new[] { observation },
        currentState);

        Assert.Equal(
    SituationType.ReturnedToShip,
    context.Situation);
    }
    
    [Fact]
    public void Resolve_NoMeaningfulTransition_ReturnsNoSituation()
    {
        var previousState =
            new CommanderState();

        previousState.SetStatus(
            CommanderStatus.OnFoot);

        var observation =
            new Observation(
                EventName: "ReceiveText",
                Timestamp: DateTimeOffset.Parse(
                    "2026-07-21T16:09:01Z"),
                RawData:
                    """
                {
                    "timestamp":"2026-07-21T16:09:01Z",
                    "event":"ReceiveText"
                }
                """);

        var currentState =
            new CommanderState();

        currentState.SetStatus(
            CommanderStatus.OnFoot);

        var resolver =
            new ContextResolver();

       var context =
    resolver.Resolve(
        previousState,
        new[] { observation },
        currentState);

        Assert.Null(
            context.Situation);
    }
    [Fact]
    public void Resolve_OnFootThenEmbarkThenSrv_DoesNotReturnReturnedToShip()
    {
        var previousState =
            new CommanderState();

        previousState.SetStatus(
            CommanderStatus.OnFoot);

        var observation =
            new Observation(
                EventName: "Embark",
                Timestamp: DateTimeOffset.Parse(
                    "2026-07-21T16:09:01Z"),
                RawData:
                    """
                {
                    "timestamp":"2026-07-21T16:09:01Z",
                    "event":"Embark",
                    "SRV":true
                }
                """);

        var currentState =
            new CommanderState();

        currentState.SetStatus(
            CommanderStatus.SRV);

        var resolver =
            new ContextResolver();

        var context =
    resolver.Resolve(
        previousState,
        new[] { observation },
        currentState);

        Assert.Null(
            context.Situation);
    }
    [Fact]
    public void Resolve_UnknownThenEmbarkThenInShip_DoesNotAssumeReturnedToShip()
    {
        var previousState =
            new CommanderState();

        var observation =
            new Observation(
                EventName: "Embark",
                Timestamp: DateTimeOffset.Parse(
                    "2026-07-21T16:09:01Z"),
                RawData:
                    """
                {
                    "timestamp":"2026-07-21T16:09:01Z",
                    "event":"Embark",
                    "SRV":false
                }
                """);

        var currentState =
            new CommanderState();

        currentState.SetStatus(
            CommanderStatus.InShip);

        var resolver =
            new ContextResolver();

        var context =
    resolver.Resolve(
        previousState,
        new[] { observation },
        currentState);

        Assert.Null(
            context.Situation);
    }

    [Fact]
    public void Resolve_ObservationBatchContainingEmbark_ReturnsReturnedToShip()
    {
        var previousState =
            new CommanderState();

        previousState.SetStatus(
            CommanderStatus.OnFoot);

        Observation[] observations =
        {
        new(
            EventName: "ReceiveText",
            Timestamp: DateTimeOffset.Parse(
                "2026-07-21T16:08:13Z"),
            RawData:
                """
                {
                    "timestamp":"2026-07-21T16:08:13Z",
                    "event":"ReceiveText"
                }
                """),

        new(
            EventName: "Embark",
            Timestamp: DateTimeOffset.Parse(
                "2026-07-21T16:09:01Z"),
            RawData:
                """
                {
                    "timestamp":"2026-07-21T16:09:01Z",
                    "event":"Embark",
                    "SRV":false
                }
                """),

        new(
            EventName: "Loadout",
            Timestamp: DateTimeOffset.Parse(
                "2026-07-21T16:09:01Z"),
            RawData:
                """
                {
                    "timestamp":"2026-07-21T16:09:01Z",
                    "event":"Loadout"
                }
                """)
    };

        var currentState =
            new CommanderState();

        currentState.SetStatus(
            CommanderStatus.InShip);

        var resolver =
            new ContextResolver();

        var context =
            resolver.Resolve(
                previousState,
                observations,
                currentState);

        Assert.Equal(
            SituationType.ReturnedToShip,
            context.Situation);
    }
}