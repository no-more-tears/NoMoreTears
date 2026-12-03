namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Incidents.GetOwnIncidents;

public sealed class GetOwnIncidentsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.Base, GetOwnIncidentsHandler.Handle)
            .WithName(EndpointName.GetOwnIncidents)
            .WithTags(EndpointTag.Incidents)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Client), nameof(UserRole.Master), nameof(UserRole.PlatformAdministrator)));
    }
}