using NoMoreTears.Modules.Dispatch.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.ConfirmStepUp;

public sealed class ConfirmStepUpCommandAuthorizationHandler(
    ICurrentUserSession currentUser)
    : DispatchSupportAuthorizationHandler<ConfirmStepUpCommand>(currentUser);