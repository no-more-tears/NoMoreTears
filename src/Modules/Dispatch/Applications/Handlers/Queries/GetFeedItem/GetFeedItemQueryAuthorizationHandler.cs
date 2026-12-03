using NoMoreTears.Modules.Dispatch.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetFeedItem;

public sealed class GetFeedItemQueryAuthorizationHandler(
    ICurrentUserSession currentUser)
    : DispatchMasterAuthorizationHandler<GetFeedItemQuery>(currentUser);