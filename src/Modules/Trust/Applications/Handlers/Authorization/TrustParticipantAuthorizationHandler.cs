using NoMoreTears.Shared.Common.Authorization;
using NoMoreTears.Shared.Common.Exceptions.Client;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;

public interface ITrustParticipantRequest
{
    Guid UserId { get; }
}

/// <summary>
///     Allows a client or a master acting on the own behalf; the service checks that the user is a party.
/// </summary>
public abstract class TrustParticipantAuthorizationHandler<TRequest>(
    ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<TRequest>(currentUser)
    where TRequest : MediatR.IBaseRequest, ITrustParticipantRequest
{
    public override Task AuthorizeAsync(
        TRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        RequireRole(typeof(TRequest).Name, UserRole.Client, UserRole.Master);

        if (CurrentUser.UserId != request.UserId)
        {
            throw new ForbiddenException("A participant can act only on the own behalf.");
        }

        return Task.CompletedTask;
    }
}