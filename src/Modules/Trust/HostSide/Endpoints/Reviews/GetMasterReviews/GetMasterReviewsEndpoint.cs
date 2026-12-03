namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Reviews.GetMasterReviews;

public sealed class GetMasterReviewsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.MasterReviews, GetMasterReviewsHandler.Handle)
            .WithName(EndpointName.GetMasterReviews)
            .WithTags(EndpointTag.Reviews)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Client), nameof(UserRole.Master), nameof(UserRole.PlatformSupport), nameof(UserRole.PlatformAdministrator)));
    }
}