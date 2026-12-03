namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Support.GetIncidents;

public sealed class GetIncidentsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.Incidents, GetIncidentsHandler.Handle)
            .WithName(EndpointName.GetIncidents)
            .WithTags(EndpointTag.Support)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.PlatformSupport), nameof(UserRole.PlatformAdministrator)));
    }
}