using NoMoreTears.Shared.Common.Authorization;
using NoMoreTears.Shared.Common.Exceptions.Client;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Authorization;

/// <summary>
///     A request of a master about the own feed.
/// </summary>
public interface IDispatchMasterRequest
{
    /// <summary>
    ///     Master on whose behalf the request is sent; it must be the current user.
    /// </summary>
    Guid MasterId { get; }
}

/// <summary>
///     Allows a request only to a user with the Master role (a verified master), on the own behalf.
/// </summary>
public abstract class DispatchMasterAuthorizationHandler<TRequest>(
    ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<TRequest>(currentUser)
    where TRequest : MediatR.IBaseRequest, IDispatchMasterRequest
{
    public override Task AuthorizeAsync(
        TRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        RequireRole(typeof(TRequest).Name, UserRole.Master);

        if (CurrentUser.UserId != request.MasterId)
        {
            throw new ForbiddenException("A master can act only on the own behalf.");
        }

        return Task.CompletedTask;
    }
}