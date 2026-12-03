namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Incidents.UploadEvidenceFile;

public sealed class UploadEvidenceFileEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.EvidenceFiles, UploadEvidenceFileHandler.Handle)
            .WithName(EndpointName.UploadEvidenceFile)
            .WithTags(EndpointTag.Incidents)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Client), nameof(UserRole.Master), nameof(UserRole.PlatformAdministrator)))
            .DisableAntiforgery()
            .WithMetadata(new RequestSizeLimitAttribute(UploadLimits.EvidenceRequestSizeInBytes));
    }
}