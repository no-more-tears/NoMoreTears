namespace NoMoreTears.Modules.Dispatch.Contracts.Requests;

public sealed record CoordinatesRequest(
    double Latitude,
    double Longitude);