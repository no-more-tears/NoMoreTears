using NoMoreTears.Modules.Dispatch.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetFeed;

public sealed class GetFeedQueryAuthorizationHandler(
    ICurrentUserSession currentUser)
    : DispatchMasterAuthorizationHandler<GetFeedQuery>(currentUser);