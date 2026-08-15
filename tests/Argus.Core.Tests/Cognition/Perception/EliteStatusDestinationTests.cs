using Argus.Core.Cognition.Perception;

namespace Argus.Core.Tests.Cognition.Perception;

public sealed class EliteStatusDestinationTests
{
    [Fact]
    public void Parse_LiveSelectedBody_PreservesDestinationFacts()
    {
        const string statusJson =
            """
            {
              "timestamp":"2026-08-15T16:48:02Z",
              "event":"Status",
              "Flags":150994952,
              "Flags2":0,
              "Pips":[4,8,0],
              "FireGroup":1,
              "GuiFocus":0,
              "Fuel":{
                "FuelMain":27.767246,
                "FuelReservoir":0.304794
              },
              "Cargo":0.000000,
              "LegalState":"Clean",
              "Balance":96400654,
              "Destination":{
                "System":673373169153,
                "Body":9,
                "Name":"Praea Euq EE-I b0 6"
              }
            }
            """;


        EliteStatus status =
            new EliteStatusParser()
                .Parse(
                    statusJson);


        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-08-15T16:48:02Z"),
            status.Timestamp);

        Assert.NotNull(
            status.Destination);

        Assert.Equal(
            673373169153L,
            status.Destination!.SystemAddress);

        Assert.Equal(
            9,
            status.Destination.BodyId);

        Assert.Equal(
            "Praea Euq EE-I b0 6",
            status.Destination.Name);
    }


    [Fact]
    public void Parse_StatusWithoutDestination_ReturnsUnknownDestination()
    {
        const string statusJson =
            """
            {
              "timestamp":"2026-08-15T16:48:02Z",
              "event":"Status",
              "Flags":150994952
            }
            """;


        EliteStatus status =
            new EliteStatusParser()
                .Parse(
                    statusJson);


        Assert.Null(
            status.Destination);
    }


    [Fact]
    public void Parse_IncompleteDestination_DoesNotInventIdentity()
    {
        const string statusJson =
            """
            {
              "timestamp":"2026-08-15T16:48:02Z",
              "event":"Status",
              "Destination":{
                "System":673373169153,
                "Name":"Praea Euq EE-I b0 6"
              }
            }
            """;


        EliteStatus status =
            new EliteStatusParser()
                .Parse(
                    statusJson);


        Assert.Null(
            status.Destination);
    }
}
