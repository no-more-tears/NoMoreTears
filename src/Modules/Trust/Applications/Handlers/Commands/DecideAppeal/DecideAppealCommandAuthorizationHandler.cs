using NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.DecideAppeal;

public sealed class DecideAppealCommandAuthorizationHandler(
    ICurrentUserSession currentUser)
    : TrustAdministratorAuthorizationHandler<DecideAppealCommand>(currentUser);