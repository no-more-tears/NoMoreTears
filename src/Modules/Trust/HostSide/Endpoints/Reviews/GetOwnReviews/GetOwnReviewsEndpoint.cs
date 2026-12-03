namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Reviews.GetOwnReviews;

public sealed class GetOwnReviewsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.Own, GetOwnReviewsHandler.Handle)
            .WithName(EndpointName.GetOwnReviews)
            .WithTags(EndpointTag.Reviews)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Client), nameof(UserRole.PlatformAdministrator)));
    }
}