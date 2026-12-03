using NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.ImposeSanction;

public sealed class ImposeSanctionCommandAuthorizationHandler(
    ICurrentUserSession currentUser)
    : TrustSupportAuthorizationHandler<ImposeSanctionCommand>(currentUser);