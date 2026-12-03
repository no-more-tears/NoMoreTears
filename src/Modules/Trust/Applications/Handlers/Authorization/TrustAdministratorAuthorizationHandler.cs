using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;

/// <summary>
///     Allows PlatformAdministrator only (appeals, FR-TRS-08).
/// </summary>
public abstract class TrustAdministratorAuthorizationHandler<TRequest>(
    ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<TRequest>(currentUser)
    where TRequest : MediatR.IBaseRequest
{
    public override Task AuthorizeAsync(
        TRequest request,
        CancellationToken cancellationToken)
    {
        RequireRole(typeof(TRequest).Name, UserRole.PlatformAdministrator);
        return Task.CompletedTask;
    }
}