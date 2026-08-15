using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Perception;
using Xunit;

namespace Argus.Core.Tests;

public class JournalPerceptionTests
{
    [Fact]
    public void Perceive_ValidJournalEvent_ReturnsObservation()
    {
        string journalLine =
            """
            {
                "timestamp":"3309-08-02T13:52:00Z",
                "event":"Embark",
                "SRV":false
            }
            """;

        var perception =
            new JournalPerception();

        Observation? observation =
            perception.Perceive(journalLine);

        Assert.NotNull(observation);

        Assert.Equal(
            "Embark",
            observation.EventName);

        Assert.Equal(
            DateTimeOffset.Parse(
                "3309-08-02T13:52:00Z"),
            observation.Timestamp);
        Assert.Equal(
journalLine,
observation.RawData);
    }
}