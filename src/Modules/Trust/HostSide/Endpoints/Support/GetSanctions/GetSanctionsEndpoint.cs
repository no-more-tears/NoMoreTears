namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Support.GetSanctions;

public sealed class GetSanctionsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.Sanctions, GetSanctionsHandler.Handle)
            .WithName(EndpointName.GetSanctions)
            .WithTags(EndpointTag.Support)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.PlatformSupport), nameof(UserRole.PlatformAdministrator)));
    }
}