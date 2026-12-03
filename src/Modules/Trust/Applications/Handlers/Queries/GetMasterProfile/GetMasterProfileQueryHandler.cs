namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetMasterProfile;

public sealed class GetMasterProfileQueryHandler(
    IReputationService reputationService) : IQueryHandler<GetMasterProfileQuery, MasterProfileResponse>
{
    public async Task<MasterProfileResponse> Handle(
        GetMasterProfileQuery request,
        CancellationToken cancellationToken)
    {
        return await reputationService.GetProfileAsync(request.MasterId, cancellationToken);
    }
}