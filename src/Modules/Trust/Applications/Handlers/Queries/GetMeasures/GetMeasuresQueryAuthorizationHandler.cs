using NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetMeasures;

public sealed class GetMeasuresQueryAuthorizationHandler(
    ICurrentUserSession currentUser)
    : TrustSupportAuthorizationHandler<GetMeasuresQuery>(currentUser);