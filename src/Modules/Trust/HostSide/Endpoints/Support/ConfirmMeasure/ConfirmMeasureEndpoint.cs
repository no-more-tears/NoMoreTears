namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Support.ConfirmMeasure;

public sealed class ConfirmMeasureEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.ConfirmMeasure, ConfirmMeasureHandler.Handle)
            .WithName(EndpointName.ConfirmMeasure)
            .WithTags(EndpointTag.Support)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.PlatformSupport), nameof(UserRole.PlatformAdministrator)));
    }
}