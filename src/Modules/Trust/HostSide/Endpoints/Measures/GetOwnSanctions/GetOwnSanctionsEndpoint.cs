namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Measures.GetOwnSanctions;

public sealed class GetOwnSanctionsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.Sanctions, GetOwnSanctionsHandler.Handle)
            .WithName(EndpointName.GetOwnSanctions)
            .WithTags(EndpointTag.Measures)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Client), nameof(UserRole.Master), nameof(UserRole.PlatformAdministrator)));
    }
}