using NoMoreTears.Shared.Common.Pagination;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetMeasures;

/// <summary>
///     Temporary measures for a human review.
/// </summary>
public sealed record GetMeasuresQuery(
    string? Status,
    string? Rule,
    Guid? SubjectId,
    int PageNumber,
    int PageSize) : IQuery<PagedResponse<MeasureResponse>>, IPagedQuery;