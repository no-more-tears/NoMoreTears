using NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetOwnIncident;

public sealed class GetOwnIncidentQueryAuthorizationHandler(
    ICurrentUserSession currentUser)
    : TrustParticipantAuthorizationHandler<GetOwnIncidentQuery>(currentUser);