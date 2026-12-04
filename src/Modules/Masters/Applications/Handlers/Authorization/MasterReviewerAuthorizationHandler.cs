using NoMoreTears.Shared.Common.Authorization;
using NoMoreTears.Shared.Common.Exceptions.Client;

namespace NoMoreTears.Modules.Masters.Applications.Handlers.Authorization;

/// <summary>
///     A review decision of PlatformSupport about a master profile.
/// </summary>
public interface IReviewedMasterRequest
{
    /// <summary>
    ///     Profile under review; it must not belong to the reviewer.
    /// </summary>
    Guid MasterId { get; }
}

/// <summary>
///     Allows review decisions to PlatformSupport (and PlatformAdministrator), but never about the own profile:
///     an employee who is also a master cannot verify, reject or release the own profile.
/// </summary>
public abstract class MasterReviewerAuthorizationHandler<TRequest>(
    ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<TRequest>(currentUser)
    where TRequest : MediatR.IBaseRequest, IReviewedMasterRequest
{
    public override Task AuthorizeAsync(
        TRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        RequireRole(typeof(TRequest).Name, UserRole.PlatformSupport);

        if (CurrentUser.UserId == request.MasterId)
        {
            throw new ForbiddenException("A reviewer cannot review the own master profile.");
        }

        return Task.CompletedTask;
    }
}
