namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Incidents.SubmitEvidence;

public sealed class SubmitEvidenceEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.Evidence, SubmitEvidenceHandler.Handle)
            .WithName(EndpointName.SubmitEvidence)
            .WithTags(EndpointTag.Incidents)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Client), nameof(UserRole.Master), nameof(UserRole.PlatformAdministrator)));
    }
}