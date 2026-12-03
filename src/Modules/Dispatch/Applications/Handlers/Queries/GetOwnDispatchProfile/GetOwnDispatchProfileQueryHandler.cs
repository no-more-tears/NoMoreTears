namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetOwnDispatchProfile;

public sealed class GetOwnDispatchProfileQueryHandler(
    IMasterService masterService) : IQueryHandler<GetOwnDispatchProfileQuery, MasterDispatchResponse>
{
    public async Task<MasterDispatchResponse> Handle(
        GetOwnDispatchProfileQuery request,
        CancellationToken cancellationToken)
    {
        return await masterService.GetAsync(request.MasterId, cancellationToken);
    }
}