using Argus.Core.Cognition.Perception;
using Xunit;

namespace Argus.Core.Tests.Cognition.Perception;

public sealed class EliteStatusSurfaceFactsTests
{
    [Fact]
    public void Parse_SurfaceStatus_PreservesEarnedPositionFacts()
    {
        const string statusJson =
            """
            {
                "timestamp":"2026-08-09T12:00:00Z",
                "event":"Status",
                "Flags":2097152,
                "Latitude":12.345,
                "Longitude":-67.890,
                "PlanetRadius":1234567.0,
                "BodyName":"Test Body"
            }
            """;


        EliteStatus status =
            new EliteStatusParser()
                .Parse(
                    statusJson);


        Assert.True(
            status.HasLatitudeLongitude);

        Assert.True(
            status.HasUsableSurfacePosition);

        Assert.Equal(
            12.345,
            status.Latitude);

        Assert.Equal(
            -67.890,
            status.Longitude);

        Assert.Equal(
            1234567.0,
            status.PlanetRadius);

        Assert.Equal(
            "Test Body",
            status.BodyName);
    }


    [Fact]
    public void CoordinatesWithoutFrontierHasLatLongFlag_AreNotClaimedUsable()
    {
        const string statusJson =
            """
            {
                "timestamp":"2026-08-09T12:00:00Z",
                "event":"Status",
                "Flags":0,
                "Latitude":12.345,
                "Longitude":-67.890,
                "PlanetRadius":1234567.0,
                "BodyName":"Test Body"
            }
            """;


        EliteStatus status =
            new EliteStatusParser()
                .Parse(
                    statusJson);


        Assert.False(
            status.HasLatitudeLongitude);

        Assert.False(
            status.HasUsableSurfacePosition);
    }
}