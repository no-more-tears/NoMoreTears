using NoMoreTears.Modules.Dispatch.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.CreatePolicy;

public sealed class CreatePolicyCommandAuthorizationHandler(
    ICurrentUserSession currentUser)
    : DispatchAdministratorAuthorizationHandler<CreatePolicyCommand>(currentUser);