namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Incidents.GetOwnIncident;

public sealed class GetOwnIncidentEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.Incident, GetOwnIncidentHandler.Handle)
            .WithName(EndpointName.GetOwnIncident)
            .WithTags(EndpointTag.Incidents)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Client), nameof(UserRole.Master), nameof(UserRole.PlatformAdministrator)));
    }
}