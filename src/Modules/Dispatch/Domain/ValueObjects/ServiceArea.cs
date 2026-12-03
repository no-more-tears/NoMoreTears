using NoMoreTears.Modules.Dispatch.Domain.Enums;
using NoMoreTears.Modules.Dispatch.Domain.Exceptions;

namespace NoMoreTears.Modules.Dispatch.Domain.ValueObjects;

/// <summary>
///     Zone served by a master, copied from Masters: a radius around a center or a polygon.
///     For proximity a polygon is treated as a circle around the average of its vertices
///     that reaches the farthest vertex.
/// </summary>
public sealed record ServiceArea
{
    /// <summary>
    ///     Shape of the area.
    /// </summary>
    public ServiceAreaKind Kind { get; }

    /// <summary>
    ///     Center of a radius area or the average of the vertices of a polygon.
    /// </summary>
    public Coordinates Center { get; }

    /// <summary>
    ///     Radius of a radius area or the distance from the center to the farthest vertex of a polygon.
    /// </summary>
    public double ReachInKilometers { get; }

    /// <summary>
    ///     Vertices of a polygon area, empty for a radius area.
    /// </summary>
    public IReadOnlyList<Coordinates> Boundary { get; }

    private ServiceArea(
        ServiceAreaKind kind,
        Coordinates center,
        double reachInKilometers,
        IReadOnlyList<Coordinates> boundary)
    {
        Kind = kind;
        Center = center;
        ReachInKilometers = reachInKilometers;
        Boundary = boundary;
    }

    /// <summary>
    ///     Creates a radius area.
    /// </summary>
    public static ServiceArea Of(
        Coordinates center,
        double radiusInKilometers)
    {
        ArgumentNullException.ThrowIfNull(center);

        if (!double.IsFinite(radiusInKilometers) || radiusInKilometers <= 0)
        {
            throw new InvalidServiceAreaException("Service radius must be a positive number.");
        }

        return new ServiceArea(ServiceAreaKind.Radius, center, radiusInKilometers, []);
    }

    /// <summary>
    ///     Creates a polygon area.
    /// </summary>
    public static ServiceArea Of(IReadOnlyCollection<Coordinates> boundary)
    {
        ArgumentNullException.ThrowIfNull(boundary);

        if (boundary.Distinct().Count() < DispatchRules.MinPolygonVertices)
        {
            throw new InvalidServiceAreaException(
                $"Service polygon must contain at least {DispatchRules.MinPolygonVertices} distinct vertices.");
        }

        var center = Coordinates.Of(
            boundary.Average(vertex => vertex.Latitude),
            boundary.Average(vertex => vertex.Longitude));
        var reach = boundary.Max(center.DistanceInKilometersTo);

        return new ServiceArea(ServiceAreaKind.Polygon, center, reach, [.. boundary]);
    }

    /// <summary>
    ///     Returns whether the given point lies inside the area.
    /// </summary>
    public bool Covers(Coordinates point)
    {
        ArgumentNullException.ThrowIfNull(point);

        return Kind is ServiceAreaKind.Radius
            ? DistanceInKilometersTo(point) <= ReachInKilometers
            : IsInsidePolygon(point);
    }

    /// <summary>
    ///     Returns the distance from the center of the area to the given point.
    /// </summary>
    public double DistanceInKilometersTo(Coordinates point) => Center.DistanceInKilometersTo(point);

    /// <inheritdoc />
    public bool Equals(ServiceArea? other)
    {
        return other is not null
            && Kind == other.Kind
            && Equals(Center, other.Center)
            && ReachInKilometers.Equals(other.ReachInKilometers)
            && Boundary.SequenceEqual(other.Boundary);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        var hash = new HashCode();

        hash.Add(Kind);
        hash.Add(Center);
        hash.Add(ReachInKilometers);

        foreach (var vertex in Boundary)
        {
            hash.Add(vertex);
        }

        return hash.ToHashCode();
    }

    private bool IsInsidePolygon(Coordinates point)
    {
        var isInside = false;
        var previous = Boundary.Count - 1;

        for (var current = 0; current < Boundary.Count; current++)
        {
            var a = Boundary[current];
            var b = Boundary[previous];

            if ((a.Latitude > point.Latitude) != (b.Latitude > point.Latitude)
                && point.Longitude < ((b.Longitude - a.Longitude) * (point.Latitude - a.Latitude) / (b.Latitude - a.Latitude)) + a.Longitude)
            {
                isInside = !isInside;
            }

            previous = current;
        }

        return isInside;
    }
}