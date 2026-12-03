using NoMoreTears.Modules.Dispatch.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetDispatchMaster;

public sealed class GetDispatchMasterQueryAuthorizationHandler(
    ICurrentUserSession currentUser)
    : DispatchSupportAuthorizationHandler<GetDispatchMasterQuery>(currentUser);