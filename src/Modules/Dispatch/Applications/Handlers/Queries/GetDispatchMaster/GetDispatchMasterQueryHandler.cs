namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetDispatchMaster;

public sealed class GetDispatchMasterQueryHandler(
    IMasterService masterService) : IQueryHandler<GetDispatchMasterQuery, MasterDispatchResponse>
{
    public async Task<MasterDispatchResponse> Handle(
        GetDispatchMasterQuery request,
        CancellationToken cancellationToken)
    {
        return await masterService.GetAsync(request.MasterId, cancellationToken);
    }
}