using NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetOwnSanctions;

public sealed class GetOwnSanctionsQueryAuthorizationHandler(
    ICurrentUserSession currentUser)
    : TrustParticipantAuthorizationHandler<GetOwnSanctionsQuery>(currentUser);