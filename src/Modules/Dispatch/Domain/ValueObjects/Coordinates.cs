using NoMoreTears.Modules.Dispatch.Domain.Exceptions;

namespace NoMoreTears.Modules.Dispatch.Domain.ValueObjects;

/// <summary>
///     Geographic point in WGS 84.
/// </summary>
public sealed record Coordinates
{
    private const double EarthRadiusInKilometers = 6371.0;

    /// <summary>
    ///     Latitude in degrees, from -90 to 90.
    /// </summary>
    public double Latitude { get; }

    /// <summary>
    ///     Longitude in degrees, from -180 to 180.
    /// </summary>
    public double Longitude { get; }

    private Coordinates(
        double latitude,
        double longitude)
    {
        Latitude = latitude;
        Longitude = longitude;
    }

    /// <summary>
    ///     Creates coordinates from latitude and longitude in degrees.
    /// </summary>
    public static Coordinates Of(
        double latitude,
        double longitude)
    {
        if (!double.IsFinite(latitude) || latitude is < -90 or > 90)
        {
            throw new InvalidServiceAreaException("Latitude must be between -90 and 90 degrees.");
        }

        if (!double.IsFinite(longitude) || longitude is < -180 or > 180)
        {
            throw new InvalidServiceAreaException("Longitude must be between -180 and 180 degrees.");
        }

        return new Coordinates(latitude, longitude);
    }

    /// <summary>
    ///     Calculates the great-circle distance to another point (haversine formula).
    /// </summary>
    public double DistanceInKilometersTo(Coordinates other)
    {
        ArgumentNullException.ThrowIfNull(other);

        var latitudeDelta = ToRadians(other.Latitude - Latitude);
        var longitudeDelta = ToRadians(other.Longitude - Longitude);
        var haversine = (Math.Sin(latitudeDelta / 2) * Math.Sin(latitudeDelta / 2))
            + (Math.Cos(ToRadians(Latitude)) * Math.Cos(ToRadians(other.Latitude))
                * Math.Sin(longitudeDelta / 2) * Math.Sin(longitudeDelta / 2));

        return 2 * EarthRadiusInKilometers * Math.Asin(Math.Min(1, Math.Sqrt(haversine)));
    }

    private static double ToRadians(double degrees) => degrees * Math.PI / 180;
}