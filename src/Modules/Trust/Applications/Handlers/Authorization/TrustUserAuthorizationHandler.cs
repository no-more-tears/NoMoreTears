using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;

/// <summary>
///     Allows every role of the platform: public data such as the profile of a master.
/// </summary>
public abstract class TrustUserAuthorizationHandler<TRequest>(
    ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<TRequest>(currentUser)
    where TRequest : MediatR.IBaseRequest
{
    public override Task AuthorizeAsync(
        TRequest request,
        CancellationToken cancellationToken)
    {
        RequireRole(typeof(TRequest).Name, UserRole.Client, UserRole.Master, UserRole.PlatformSupport);
        return Task.CompletedTask;
    }
}