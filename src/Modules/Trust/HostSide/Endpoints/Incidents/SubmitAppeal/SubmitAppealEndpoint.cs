namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Incidents.SubmitAppeal;

public sealed class SubmitAppealEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.Appeal, SubmitAppealHandler.Handle)
            .WithName(EndpointName.SubmitAppeal)
            .WithTags(EndpointTag.Incidents)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Client), nameof(UserRole.Master), nameof(UserRole.PlatformAdministrator)));
    }
}