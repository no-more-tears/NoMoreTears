using NoMoreTears.Modules.Masters.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Masters.Applications.Handlers.Commands.RejectMaster;

public sealed class RejectMasterCommandAuthorizationHandler(
    ICurrentUserSession currentUser)
    : MasterReviewerAuthorizationHandler<RejectMasterCommand>(currentUser);
