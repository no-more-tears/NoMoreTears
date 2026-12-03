using NoMoreTears.Modules.Dispatch.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetCurrentPolicy;

public sealed class GetCurrentPolicyQueryAuthorizationHandler(
    ICurrentUserSession currentUser)
    : DispatchSupportAuthorizationHandler<GetCurrentPolicyQuery>(currentUser);