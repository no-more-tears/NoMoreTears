using NoMoreTears.Modules.Dispatch.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetPolicy;

public sealed class GetPolicyQueryAuthorizationHandler(
    ICurrentUserSession currentUser)
    : DispatchSupportAuthorizationHandler<GetPolicyQuery>(currentUser);