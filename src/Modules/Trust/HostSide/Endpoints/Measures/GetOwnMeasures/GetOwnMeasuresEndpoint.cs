namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Measures.GetOwnMeasures;

public sealed class GetOwnMeasuresEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.Base, GetOwnMeasuresHandler.Handle)
            .WithName(EndpointName.GetOwnMeasures)
            .WithTags(EndpointTag.Measures)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Client), nameof(UserRole.Master), nameof(UserRole.PlatformAdministrator)));
    }
}