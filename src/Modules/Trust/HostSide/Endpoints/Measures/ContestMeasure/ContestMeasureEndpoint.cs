namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Measures.ContestMeasure;

public sealed class ContestMeasureEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.Contest, ContestMeasureHandler.Handle)
            .WithName(EndpointName.ContestMeasure)
            .WithTags(EndpointTag.Measures)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Client), nameof(UserRole.Master), nameof(UserRole.PlatformAdministrator)));
    }
}