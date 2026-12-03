using NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetMasterProfile;

public sealed class GetMasterProfileQueryAuthorizationHandler(
    ICurrentUserSession currentUser)
    : TrustUserAuthorizationHandler<GetMasterProfileQuery>(currentUser);