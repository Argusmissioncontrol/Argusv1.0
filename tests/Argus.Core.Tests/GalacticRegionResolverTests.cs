using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

public sealed class GalacticRegionResolverTests
{
    private readonly GalacticRegionResolver _resolver =
        new();


    [Fact]
    public void Resolve_MissingSystemAddress_ReturnsNoRegion()
    {
        GalacticRegion? result =
            _resolver.Resolve(
                null);


        Assert.Null(
            result);
    }


    [Fact]
    public void Resolve_NonPositiveSystemAddress_ReturnsNoRegion()
    {
        Assert.Null(
            _resolver.Resolve(
                0));

        Assert.Null(
            _resolver.Resolve(
                -1));
    }


    [Fact]
    public void Resolve_PositiveAddressOutsideRegionMap_ReturnsNoRegion()
    {
        GalacticRegion? result =
            _resolver.Resolve(
                1);


        Assert.Null(
            result);
    }


    [Fact]
    public void Resolve_SyntheticInnerOrionSpurBoxel_ReturnsExpectedCodexRegion()
    {
        // Synthetic mass-code-zero SystemAddress.
        //
        // It decodes to a boxel approximately (-5, -5, -5) ly from the
        // reference origin, safely within the current map's Inner Orion Spur
        // region.
        //
        // The fixture exercises the real SystemAddress -> boxel -> region
        // path without depending on an online system-name lookup.

        const long systemAddress =
            5367098788688;


        GalacticRegion result =
            Assert.IsType<GalacticRegion>(
                _resolver.Resolve(
                    systemAddress));


        Assert.Equal(
            systemAddress,
            result.SystemAddress);

        Assert.Equal(
            18,
            result.RegionId);

        Assert.Equal(
            "Inner Orion Spur",
            result.RegionName);
    }
}
