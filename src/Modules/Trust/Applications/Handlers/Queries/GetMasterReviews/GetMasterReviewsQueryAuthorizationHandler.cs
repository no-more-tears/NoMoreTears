using NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetMasterReviews;

public sealed class GetMasterReviewsQueryAuthorizationHandler(
    ICurrentUserSession currentUser)
    : TrustUserAuthorizationHandler<GetMasterReviewsQuery>(currentUser);