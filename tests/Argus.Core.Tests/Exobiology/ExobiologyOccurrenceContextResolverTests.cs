using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

public sealed class ExobiologyOccurrenceContextResolverTests
{
    private readonly ExobiologyOccurrenceContextResolver _resolver =
        new();


    [Fact]
    public void PlanetA_SystemAddressResolvesInnerOrionSpurContext()
    {
        BodyEnvironmentFacts body =
            Body(
                84256101090);


        ExobiologyOccurrenceContext result =
            _resolver.Resolve(
                body);


        Assert.Same(
            body,
            result.Body);


        GalacticRegion region =
            Assert.IsType<GalacticRegion>(
                result.GalacticRegion);


        Assert.Equal(
            84256101090,
            region.SystemAddress);

        Assert.Equal(
            18,
            region.RegionId);

        Assert.Equal(
            "Inner Orion Spur",
            region.RegionName);
    }


    [Fact]
    public void UnmappedSystemAddress_PreservesBodyAndDoesNotInventRegion()
    {
        BodyEnvironmentFacts body =
            Body(
                1);


        ExobiologyOccurrenceContext result =
            _resolver.Resolve(
                body);


        Assert.Same(
            body,
            result.Body);

        Assert.Null(
            result.GalacticRegion);
    }


    private static BodyEnvironmentFacts Body(
        long systemAddress)
    {
        return new BodyEnvironmentFacts(
            Key:
                new BodyEnvironmentKey(
                    systemAddress,
                    28),
            BodyName:
                "Test Body",
            PlanetClass:
                "Rocky body",
            Atmosphere:
                null,
            AtmosphereType:
                null,
            AtmosphereComposition:
                null,
            Volcanism:
                null,
            SurfaceTemperature:
                null,
            SurfaceGravity:
                null,
            SurfacePressure:
                null,
            Landable:
                null,
            MassEM:
                null,
            Radius:
                null,
            LatestObservedAtUtc:
                null);
    }
}
