using NoMoreTears.Shared.Common.Authorization;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Authorization;

/// <summary>
///     Allows a request only to platform administrators.
/// </summary>
public abstract class DispatchAdministratorAuthorizationHandler<TRequest>(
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