namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetCurrentPolicy;

public sealed class GetCurrentPolicyQueryHandler(
    IPolicyService policyService) : IQueryHandler<GetCurrentPolicyQuery, DispatchPolicyResponse>
{
    public async Task<DispatchPolicyResponse> Handle(
        GetCurrentPolicyQuery request,
        CancellationToken cancellationToken)
    {
        return await policyService.GetCurrentAsync(cancellationToken);
    }
}