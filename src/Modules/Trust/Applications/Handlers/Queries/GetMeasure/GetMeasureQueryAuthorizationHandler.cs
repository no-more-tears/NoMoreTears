using NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetMeasure;

public sealed class GetMeasureQueryAuthorizationHandler(
    ICurrentUserSession currentUser)
    : TrustSupportAuthorizationHandler<GetMeasureQuery>(currentUser);