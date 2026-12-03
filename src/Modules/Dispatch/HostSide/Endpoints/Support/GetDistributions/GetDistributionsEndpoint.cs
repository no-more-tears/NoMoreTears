namespace NoMoreTears.Modules.Dispatch.HostSide.Endpoints.Support.GetDistributions;

public sealed class GetDistributionsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.Distributions, GetDistributionsHandler.Handle)
            .WithName(EndpointName.GetDistributions)
            .WithTags(EndpointTag.Support)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.PlatformSupport), nameof(UserRole.PlatformAdministrator)));
    }
}