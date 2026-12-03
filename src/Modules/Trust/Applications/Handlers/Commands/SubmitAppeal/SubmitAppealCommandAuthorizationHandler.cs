using NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.SubmitAppeal;

public sealed class SubmitAppealCommandAuthorizationHandler(
    ICurrentUserSession currentUser)
    : TrustParticipantAuthorizationHandler<SubmitAppealCommand>(currentUser);