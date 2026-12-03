using NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetIncident;

public sealed class GetIncidentQueryAuthorizationHandler(
    ICurrentUserSession currentUser)
    : TrustSupportAuthorizationHandler<GetIncidentQuery>(currentUser);