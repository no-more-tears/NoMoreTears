using NoMoreTears.Shared.Common.Pagination;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetOwnMeasures;

public sealed class GetOwnMeasuresQueryHandler(
    IMeasureService measureService) : IQueryHandler<GetOwnMeasuresQuery, PagedResponse<MeasureResponse>>
{
    public async Task<PagedResponse<MeasureResponse>> Handle(
        GetOwnMeasuresQuery request,
        CancellationToken cancellationToken)
    {
        return await measureService.GetOwnPageAsync(request.UserId, request.PageNumber, request.PageSize, cancellationToken);
    }
}