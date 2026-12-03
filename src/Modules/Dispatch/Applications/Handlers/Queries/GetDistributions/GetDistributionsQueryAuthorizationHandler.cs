using NoMoreTears.Modules.Dispatch.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetDistributions;

public sealed class GetDistributionsQueryAuthorizationHandler(
    ICurrentUserSession currentUser)
    : DispatchSupportAuthorizationHandler<GetDistributionsQuery>(currentUser);