namespace NoMoreTears.Modules.Dispatch.HostSide.Endpoints.Support.GetDispatchMaster;

public sealed class GetDispatchMasterEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.Master, GetDispatchMasterHandler.Handle)
            .WithName(EndpointName.GetDispatchMaster)
            .WithTags(EndpointTag.Support)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.PlatformSupport), nameof(UserRole.PlatformAdministrator)));
    }
}