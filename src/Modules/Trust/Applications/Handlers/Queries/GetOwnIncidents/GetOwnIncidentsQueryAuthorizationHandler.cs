using NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetOwnIncidents;

public sealed class GetOwnIncidentsQueryAuthorizationHandler(
    ICurrentUserSession currentUser)
    : TrustParticipantAuthorizationHandler<GetOwnIncidentsQuery>(currentUser);