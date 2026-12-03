using NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetOwnReviews;

public sealed class GetOwnReviewsQueryAuthorizationHandler(
    ICurrentUserSession currentUser)
    : TrustClientAuthorizationHandler<GetOwnReviewsQuery>(currentUser);