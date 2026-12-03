using NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.ContestMeasure;

public sealed class ContestMeasureCommandAuthorizationHandler(
    ICurrentUserSession currentUser)
    : TrustParticipantAuthorizationHandler<ContestMeasureCommand>(currentUser);