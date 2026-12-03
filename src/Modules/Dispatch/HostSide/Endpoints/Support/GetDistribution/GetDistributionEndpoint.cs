namespace NoMoreTears.Modules.Dispatch.HostSide.Endpoints.Support.GetDistribution;

public sealed class GetDistributionEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.Distribution, GetDistributionHandler.Handle)
            .WithName(EndpointName.GetDistribution)
            .WithTags(EndpointTag.Support)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.PlatformSupport), nameof(UserRole.PlatformAdministrator)));
    }
}