namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetMeasure;

/// <summary>
///     Temporary measure with its audit trail.
/// </summary>
public sealed record GetMeasureQuery(
    Guid MeasureId) : IQuery<MeasureResponse>;