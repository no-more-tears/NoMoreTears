using NoMoreTears.Shared.Common.Pagination;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetOwnSanctions;

public sealed class GetOwnSanctionsQueryHandler(
    ISanctionService sanctionService) : IQueryHandler<GetOwnSanctionsQuery, PagedResponse<SanctionResponse>>
{
    public async Task<PagedResponse<SanctionResponse>> Handle(
        GetOwnSanctionsQuery request,
        CancellationToken cancellationToken)
    {
        return await sanctionService.GetOwnPageAsync(request.UserId, request.PageNumber, request.PageSize, cancellationToken);
    }
}