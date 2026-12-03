namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetPolicy;

public sealed class GetPolicyQueryHandler(
    IPolicyService policyService) : IQueryHandler<GetPolicyQuery, DispatchPolicyResponse>
{
    public async Task<DispatchPolicyResponse> Handle(
        GetPolicyQuery request,
        CancellationToken cancellationToken)
    {
        return await policyService.GetAsync(request.PolicyId, cancellationToken);
    }
}