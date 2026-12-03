using NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.LeaveReview;

public sealed class LeaveReviewCommandAuthorizationHandler(
    ICurrentUserSession currentUser)
    : TrustClientAuthorizationHandler<LeaveReviewCommand>(currentUser);