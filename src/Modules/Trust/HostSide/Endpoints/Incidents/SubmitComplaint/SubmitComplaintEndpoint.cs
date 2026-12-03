namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Incidents.SubmitComplaint;

public sealed class SubmitComplaintEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.Complaints, SubmitComplaintHandler.Handle)
            .WithName(EndpointName.SubmitComplaint)
            .WithTags(EndpointTag.Incidents)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Client), nameof(UserRole.Master), nameof(UserRole.PlatformAdministrator)));
    }
}