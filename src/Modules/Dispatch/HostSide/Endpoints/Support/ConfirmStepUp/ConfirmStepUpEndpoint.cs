namespace NoMoreTears.Modules.Dispatch.HostSide.Endpoints.Support.ConfirmStepUp;

public sealed class ConfirmStepUpEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.ConfirmStepUp, ConfirmStepUpHandler.Handle)
            .WithName(EndpointName.ConfirmStepUp)
            .WithTags(EndpointTag.Support)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.PlatformSupport), nameof(UserRole.PlatformAdministrator)));
    }
}