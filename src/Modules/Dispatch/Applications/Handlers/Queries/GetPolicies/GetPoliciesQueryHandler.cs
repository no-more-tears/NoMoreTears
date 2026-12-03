using NoMoreTears.Shared.Common.Pagination;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetPolicies;

public sealed class GetPoliciesQueryHandler(
    IPolicyService policyService) : IQueryHandler<GetPoliciesQuery, PagedResponse<DispatchPolicyResponse>>
{
    public async Task<PagedResponse<DispatchPolicyResponse>> Handle(
        GetPoliciesQuery request,
        CancellationToken cancellationToken)
    {
        return await policyService.GetPageAsync(request.PageNumber, request.PageSize, cancellationToken);
    }
}