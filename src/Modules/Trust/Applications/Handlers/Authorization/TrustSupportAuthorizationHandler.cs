using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;

/// <summary>
///     Allows PlatformSupport (arbiters) and PlatformAdministrator.
/// </summary>
public abstract class TrustSupportAuthorizationHandler<TRequest>(
    ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<TRequest>(currentUser)
    where TRequest : MediatR.IBaseRequest
{
    public override Task AuthorizeAsync(
        TRequest request,
        CancellationToken cancellationToken)
    {
        RequireRole(typeof(TRequest).Name, UserRole.PlatformSupport);
        return Task.CompletedTask;
    }
}