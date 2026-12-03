namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Reviews.LeaveReview;

public sealed class LeaveReviewEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.Base, LeaveReviewHandler.Handle)
            .WithName(EndpointName.LeaveReview)
            .WithTags(EndpointTag.Reviews)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Client), nameof(UserRole.PlatformAdministrator)));
    }
}