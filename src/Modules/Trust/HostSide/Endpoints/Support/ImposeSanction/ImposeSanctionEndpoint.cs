namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Support.ImposeSanction;

public sealed class ImposeSanctionEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.IncidentSanctions, ImposeSanctionHandler.Handle)
            .WithName(EndpointName.ImposeSanction)
            .WithTags(EndpointTag.Support)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.PlatformSupport), nameof(UserRole.PlatformAdministrator)));
    }
}