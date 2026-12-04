using NoMoreTears.Modules.Masters.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Masters.Applications.Handlers.Commands.ReleaseVerificationHold;

public sealed class ReleaseVerificationHoldCommandAuthorizationHandler(
    ICurrentUserSession currentUser)
    : MasterReviewerAuthorizationHandler<ReleaseVerificationHoldCommand>(currentUser);
