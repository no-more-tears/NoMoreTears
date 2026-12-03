using NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.LiftMeasure;

public sealed class LiftMeasureCommandAuthorizationHandler(
    ICurrentUserSession currentUser)
    : TrustSupportAuthorizationHandler<LiftMeasureCommand>(currentUser);