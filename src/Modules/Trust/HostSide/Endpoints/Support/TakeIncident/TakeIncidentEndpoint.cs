namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Support.TakeIncident;

public sealed class TakeIncidentEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.Take, TakeIncidentHandler.Handle)
            .WithName(EndpointName.TakeIncident)
            .WithTags(EndpointTag.Support)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.PlatformSupport), nameof(UserRole.PlatformAdministrator)));
    }
}