using NoMoreTears.Modules.Masters.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Masters.Applications.Handlers.Commands.PlaceVerificationHold;

public sealed class PlaceVerificationHoldCommandAuthorizationHandler(
    ICurrentUserSession currentUser)
    : MasterReviewerAuthorizationHandler<PlaceVerificationHoldCommand>(currentUser);
