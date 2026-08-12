namespace EliteDangerousRegionMap;

internal readonly record struct RegionLookupResult(
    int Id,
    string Name);


public static partial class RegionMap
{
    private const double OriginX =
        -49985.0;

    private const double OriginZ =
        -24105.0;


    /// <summary>
    /// Resolve the Codex region for the boxel encoded by Frontier's
    /// system address / id64.
    ///
    /// This is deterministic and offline.
    /// </summary>
    internal static RegionLookupResult? FindRegionForSystemAddress(
        long systemAddress)
    {
        if (systemAddress <= 0)
        {
            return null;
        }


        int massCode =
            (int)(
                systemAddress &
                7);


        int xShift =
            30 -
            (
                massCode *
                2
            );


        long coordinateMask =
            0x3FFF >>
            massCode;


        long xIndex =
            (
                (
                    systemAddress >>
                    xShift
                ) &
                coordinateMask
            ) <<
            massCode;


        long zIndex =
            (
                (
                    systemAddress >>
                    3
                ) &
                coordinateMask
            ) <<
            massCode;


        double x =
            xIndex *
            10.0 +
            OriginX;


        double z =
            zIndex *
            10.0 +
            OriginZ;


        return FindRegion(
            x,
            z);
    }


    private static RegionLookupResult? FindRegion(
        double x,
        double z)
    {
        int mapX =
            (int)(
                (
                    x -
                    OriginX
                ) *
                83.0 /
                4096.0);


        int mapZ =
            (int)(
                (
                    z -
                    OriginZ
                ) *
                83.0 /
                4096.0);


        if (
            mapX < 0 ||
            mapZ < 0 ||
            mapZ >= RegionMapLines.Length
        )
        {
            return null;
        }


        (int, int)[] row =
            RegionMapLines[
                mapZ];


        int cursor =
            0;


        foreach (
            (int length, int regionId) in
            row)
        {
            if (
                mapX <
                cursor +
                length
            )
            {
                if (
                    regionId <= 0 ||
                    regionId >=
                        RegionNames.Length
                )
                {
                    return null;
                }


                string? name =
                    RegionNames[
                        regionId];


                if (
                    string.IsNullOrWhiteSpace(
                        name)
                )
                {
                    return null;
                }


                return new RegionLookupResult(
                    regionId,
                    name);
            }


            cursor +=
                length;
        }


        return null;
    }
}
