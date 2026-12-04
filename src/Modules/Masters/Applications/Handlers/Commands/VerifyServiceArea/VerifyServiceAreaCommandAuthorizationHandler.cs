using NoMoreTears.Modules.Masters.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Masters.Applications.Handlers.Commands.VerifyServiceArea;

public sealed class VerifyServiceAreaCommandAuthorizationHandler(
    ICurrentUserSession currentUser)
    : MasterReviewerAuthorizationHandler<VerifyServiceAreaCommand>(currentUser);
