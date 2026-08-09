namespace Argus.Core.Cognition.Context;

/// <summary>
/// Deterministic great-circle distance over a spherical body.
///
/// Latitude and longitude are degrees.
///
/// Body radius and returned distance use the same unit. ARGUS supplies
/// Status.json PlanetRadius and treats the resulting operational distance as
/// metres, matching the established Elite tooling convention.
///
/// This class performs geometry only.
///
/// It knows nothing about biology, sampling, judgement, or communication.
/// </summary>
public static class PlanetarySurfaceDistance
{
    private const double DegreesToRadians =
        Math.PI / 180.0;


    public static double Calculate(
        double latitudeA,
        double longitudeA,
        double latitudeB,
        double longitudeB,
        double bodyRadius)
    {
        if (bodyRadius <= 0.0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(bodyRadius));
        }


        double latitudeARadians =
            latitudeA *
            DegreesToRadians;

        double latitudeBRadians =
            latitudeB *
            DegreesToRadians;

        double latitudeDifference =
            (
                latitudeB -
                latitudeA
            ) *
            DegreesToRadians;

        double longitudeDifference =
            (
                longitudeB -
                longitudeA
            ) *
            DegreesToRadians;


        double sinLatitude =
            Math.Sin(
                latitudeDifference /
                2.0);

        double sinLongitude =
            Math.Sin(
                longitudeDifference /
                2.0);


        double haversine =
            sinLatitude *
            sinLatitude +
            Math.Cos(
                latitudeARadians) *
            Math.Cos(
                latitudeBRadians) *
            sinLongitude *
            sinLongitude;


        haversine =
            Math.Clamp(
                haversine,
                0.0,
                1.0);


        double centralAngle =
            2.0 *
            Math.Asin(
                Math.Sqrt(
                    haversine));


        return
            bodyRadius *
            centralAngle;
    }
}