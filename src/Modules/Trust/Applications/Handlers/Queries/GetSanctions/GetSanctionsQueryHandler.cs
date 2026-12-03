using NoMoreTears.Shared.Common.Pagination;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetSanctions;

public sealed class GetSanctionsQueryHandler(
    ISanctionService sanctionService) : IQueryHandler<GetSanctionsQuery, PagedResponse<SanctionResponse>>
{
    public async Task<PagedResponse<SanctionResponse>> Handle(
        GetSanctionsQuery request,
        CancellationToken cancellationToken)
    {
        return await sanctionService.GetPageAsync(request.SubjectId, request.IsActive, request.PageNumber, request.PageSize, cancellationToken);
    }
}