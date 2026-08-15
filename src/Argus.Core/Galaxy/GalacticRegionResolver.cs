namespace Argus.Core;

/// <summary>
/// Resolves Frontier's stable SystemAddress into Codex galactic-region
/// knowledge using the vendored deterministic EliteDangerousRegionMap data.
///
/// No network lookup is performed.
///
/// Failure to establish a region returns null rather than inventing one.
/// </summary>
public sealed class GalacticRegionResolver
{
    public GalacticRegion? Resolve(
        long? systemAddress)
    {
        if (
            !systemAddress.HasValue ||
            systemAddress.Value <= 0
        )
        {
            return null;
        }


        EliteDangerousRegionMap.RegionLookupResult? lookup =
            EliteDangerousRegionMap.RegionMap
                .FindRegionForSystemAddress(
                    systemAddress.Value);


        if (!lookup.HasValue)
        {
            return null;
        }


        return new GalacticRegion(
            SystemAddress:
                systemAddress.Value,
            RegionId:
                lookup.Value.Id,
            RegionName:
                lookup.Value.Name);
    }
}
