using NoMoreTears.Shared.Common.Authorization;
using NoMoreTears.Shared.Common.Exceptions.Client;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;

public interface ITrustClientRequest
{
    Guid ClientId { get; }
}

/// <summary>
///     Allows a client acting on the own behalf.
/// </summary>
public abstract class TrustClientAuthorizationHandler<TRequest>(
    ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<TRequest>(currentUser)
    where TRequest : MediatR.IBaseRequest, ITrustClientRequest
{
    public override Task AuthorizeAsync(
        TRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        RequireRole(typeof(TRequest).Name, UserRole.Client);

        if (CurrentUser.UserId != request.ClientId)
        {
            throw new ForbiddenException("A client can act only on the own behalf.");
        }

        return Task.CompletedTask;
    }
}