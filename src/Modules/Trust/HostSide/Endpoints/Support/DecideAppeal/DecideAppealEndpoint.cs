namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Support.DecideAppeal;

public sealed class DecideAppealEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.AppealDecision, DecideAppealHandler.Handle)
            .WithName(EndpointName.DecideAppeal)
            .WithTags(EndpointTag.Support)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.PlatformAdministrator)));
    }
}