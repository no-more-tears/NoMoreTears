using NoMoreTears.Shared.Common.Pagination;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetMeasures;

public sealed class GetMeasuresQueryHandler(
    IMeasureService measureService) : IQueryHandler<GetMeasuresQuery, PagedResponse<MeasureResponse>>
{
    public async Task<PagedResponse<MeasureResponse>> Handle(
        GetMeasuresQuery request,
        CancellationToken cancellationToken)
    {
        return await measureService.GetPageAsync(request.Status, request.Rule, request.SubjectId, request.PageNumber, request.PageSize, cancellationToken);
    }
}