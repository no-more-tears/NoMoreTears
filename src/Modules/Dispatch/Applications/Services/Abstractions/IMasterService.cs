using NoMoreTears.Modules.Dispatch.Contracts.Requests;
using NoMoreTears.Modules.Dispatch.Contracts.Responses;

namespace NoMoreTears.Modules.Dispatch.Applications.Services.Abstractions;

/// <summary>
///     Masters as seen by Dispatch: feed access from Masters, results from Requests, reputation and measures from Trust.
/// </summary>
public interface IMasterService
{
    Task<MasterDispatchResponse> GetAsync(
        Guid masterId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Replaces the feed access with the newer state published by Masters; older states are ignored.
    /// </summary>
    Task SaveAccessAsync(
        Guid masterId,
        IReadOnlyCollection<Guid> categoryIds,
        ServiceAreaRequest serviceArea,
        WorkScheduleRequest workSchedule,
        bool isAvailable,
        DateTimeOffset? suspendedUntil,
        DateTimeOffset snapshotAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Replaces the reputation with the newer calculation of Trust.
    /// </summary>
    Task UpdateReputationAsync(
        Guid masterId,
        double reputation,
        DateTimeOffset calculatedAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Frees the slot of an accepted request that ended; <paramref name="outcome"/> is one of
    ///     <c>Completed</c>, <c>NoShow</c>, <c>RefusedByMaster</c>, <c>CancelledByClient</c>.
    /// </summary>
    Task FinishAssignmentAsync(
        Guid masterId,
        Guid requestId,
        string outcome,
        DateTimeOffset finishedAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Applies the effects of a Trust sanction or temporary measure; effects applied before are skipped.
    /// </summary>
    Task ApplyMeasureAsync(
        Guid masterId,
        Guid measureId,
        IReadOnlyCollection<string> kinds,
        DateTimeOffset startsAt,
        DateTimeOffset? endsAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Lifts all effects of a Trust sanction or temporary measure, when they were applied.
    /// </summary>
    Task LiftMeasureAsync(
        Guid masterId,
        Guid measureId,
        DateTimeOffset liftedAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Clears the step-up requirement after an arbiter confirmed the master is not automated.
    /// </summary>
    Task<MasterDispatchResponse> ConfirmStepUpAsync(
        Guid masterId,
        CancellationToken cancellationToken);
}