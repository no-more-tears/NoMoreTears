namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Support.DecideIncident;

public sealed class DecideIncidentEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.Decision, DecideIncidentHandler.Handle)
            .WithName(EndpointName.DecideIncident)
            .WithTags(EndpointTag.Support)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.PlatformSupport), nameof(UserRole.PlatformAdministrator)));
    }
}