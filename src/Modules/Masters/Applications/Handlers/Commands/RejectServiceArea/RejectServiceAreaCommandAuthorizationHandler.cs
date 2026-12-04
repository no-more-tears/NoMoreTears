using NoMoreTears.Modules.Masters.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Masters.Applications.Handlers.Commands.RejectServiceArea;

public sealed class RejectServiceAreaCommandAuthorizationHandler(
    ICurrentUserSession currentUser)
    : MasterReviewerAuthorizationHandler<RejectServiceAreaCommand>(currentUser);
