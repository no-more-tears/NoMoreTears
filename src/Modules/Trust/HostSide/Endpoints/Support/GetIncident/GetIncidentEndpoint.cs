namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Support.GetIncident;

public sealed class GetIncidentEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.Incident, GetIncidentHandler.Handle)
            .WithName(EndpointName.GetIncident)
            .WithTags(EndpointTag.Support)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.PlatformSupport), nameof(UserRole.PlatformAdministrator)));
    }
}