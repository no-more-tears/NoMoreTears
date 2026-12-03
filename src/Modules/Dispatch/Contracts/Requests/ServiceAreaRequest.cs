namespace NoMoreTears.Modules.Dispatch.Contracts.Requests;

/// <summary>
///     Zone served by a master as published by Masters. <see cref="Kind"/> is <c>Radius</c> or <c>Polygon</c>.
/// </summary>
public sealed record ServiceAreaRequest(
    string Kind,
    CoordinatesRequest? Center,
    double? RadiusInKilometers,
    IReadOnlyList<CoordinatesRequest> Boundary);