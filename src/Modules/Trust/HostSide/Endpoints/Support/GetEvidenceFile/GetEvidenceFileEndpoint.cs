namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Support.GetEvidenceFile;

public sealed class GetEvidenceFileEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.EvidenceFile, GetEvidenceFileHandler.Handle)
            .WithName(EndpointName.GetEvidenceFile)
            .WithTags(EndpointTag.Support)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.PlatformSupport), nameof(UserRole.PlatformAdministrator)));
    }
}