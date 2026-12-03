using NoMoreTears.Modules.Trust.Contracts.Responses;

namespace NoMoreTears.Modules.Trust.Applications.Services.Abstractions;

/// <summary>
///     Reputation of masters (FR-TRS-02) and their public profile (FR-TRS-12).
/// </summary>
public interface IReputationService
{
    /// <summary>
    ///     Returns the public profile of a master.
    /// </summary>
    Task<MasterProfileResponse> GetProfileAsync(
        Guid masterId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Creates the reputation of a new master; the moment is the start of the experience on the platform.
    /// </summary>
    Task<MasterProfileResponse> RegisterAsync(
        Guid masterId,
        DateTimeOffset registeredAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Recalculates the reputation after a relevant event.
    /// </summary>
    Task<MasterProfileResponse> RecalculateAsync(
        Guid masterId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Recalculates reputations not calculated for a day: review weights and 90-day indicators change with time.
    /// </summary>
    Task<IReadOnlyList<MasterProfileResponse>> RecalculateStaleAsync(
        int batchSize,
        CancellationToken cancellationToken);
}