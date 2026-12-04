namespace NoMoreTears.Modules.Requests.Applications.Services.Abstractions;

/// <summary>
///     Applies publication restrictions of Trust to clients.
/// </summary>
public interface IRestrictionService
{
    /// <summary>
    ///     Records a restriction; returns <c>false</c> when it is already known.
    /// </summary>
    Task<bool> ApplyAsync(
        Guid restrictionId,
        Guid clientId,
        string kind,
        DateTimeOffset imposedAt,
        DateTimeOffset? expiresAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Lifts a restriction; returns <c>false</c> when it is already lifted. A lifting that arrives before
    ///     the restriction is recorded as a lifted restriction, so the late restriction is ignored.
    /// </summary>
    Task<bool> LiftAsync(
        Guid restrictionId,
        Guid clientId,
        string kind,
        DateTimeOffset liftedAt,
        CancellationToken cancellationToken);
}