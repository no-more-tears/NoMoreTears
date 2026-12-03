using NoMoreTears.Modules.Dispatch.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetOwnDispatchProfile;

public sealed class GetOwnDispatchProfileQueryAuthorizationHandler(
    ICurrentUserSession currentUser)
    : DispatchMasterAuthorizationHandler<GetOwnDispatchProfileQuery>(currentUser);