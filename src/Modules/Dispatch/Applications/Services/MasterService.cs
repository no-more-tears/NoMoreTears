using Microsoft.Extensions.Logging;
using NoMoreTears.Modules.Dispatch.Applications.Services.Abstractions;
using NoMoreTears.Modules.Dispatch.Applications.Services.Extensions;
using NoMoreTears.Modules.Dispatch.Applications.Services.Mappings;
using NoMoreTears.Modules.Dispatch.Contracts.Requests;
using NoMoreTears.Modules.Dispatch.Contracts.Responses;
using NoMoreTears.Modules.Dispatch.Domain.Aggregates;
using NoMoreTears.Modules.Dispatch.Domain.Enums;
using NoMoreTears.Modules.Dispatch.Domain.ValueObjects;
using NoMoreTears.Shared.Postgres.Abstractions.Repositories;

namespace NoMoreTears.Modules.Dispatch.Applications.Services;

/// <summary>
///     Keeps the Dispatch view of masters up to date (anti-corruption layer for Masters, Requests and Trust).
///     Events may arrive out of order or before the master is known; unknown masters are created on demand.
/// </summary>
public sealed class MasterService(
    IRepository<Master, Guid> masters,
    IRepository<DispatchPolicy, Guid> policies,
    TimeProvider timeProvider,
    ILogger<MasterService> logger) : IMasterService
{
    /// <inheritdoc />
    public async Task<MasterDispatchResponse> GetAsync(
        Guid masterId,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var master = await masters.FindForReadingAsync(masterId, cancellationToken)
            ?? throw RepositoryExtensions.MasterNotFound(masterId);
        var policy = await policies.GetEffectiveAsync(now, cancellationToken);

        return master.ToResponse(policy, now);
    }

    /// <inheritdoc />
    public async Task SaveAccessAsync(
        Guid masterId,
        IReadOnlyCollection<Guid> categoryIds,
        ServiceAreaRequest serviceArea,
        WorkScheduleRequest workSchedule,
        bool isAvailable,
        DateTimeOffset? suspendedUntil,
        DateTimeOffset snapshotAt,
        CancellationToken cancellationToken)
    {
        var access = FeedAccess.Of(
            categoryIds,
            serviceArea.ToServiceArea(),
            workSchedule.ToWorkSchedule(),
            isAvailable,
            suspendedUntil);

        var master = await masters.FindTrackedAsync(masterId, cancellationToken);

        if (master is null)
        {
            master = Master.Create(masterId, snapshotAt);
            master.RefreshAccess(access, snapshotAt);
            await masters.CreateAsync(master, cancellationToken);
        }
        else if (master.RefreshAccess(access, snapshotAt))
        {
            await masters.UpdateAsync(master, cancellationToken);
        }

        logger.LogInformation("Feed access of master {MasterId} saved", masterId);
    }

    /// <inheritdoc />
    public async Task UpdateReputationAsync(
        Guid masterId,
        double reputation,
        DateTimeOffset calculatedAt,
        CancellationToken cancellationToken)
    {
        var master = await masters.FindTrackedAsync(masterId, cancellationToken);

        if (master is null)
        {
            master = Master.Create(masterId, calculatedAt);
            master.UpdateReputation(reputation, calculatedAt);
            await masters.CreateAsync(master, cancellationToken);
        }
        else if (master.UpdateReputation(reputation, calculatedAt))
        {
            await masters.UpdateAsync(master, cancellationToken);
        }

        logger.LogInformation("Reputation of master {MasterId} updated", masterId);
    }

    /// <inheritdoc />
    public async Task FinishAssignmentAsync(
        Guid masterId,
        Guid requestId,
        string outcome,
        DateTimeOffset finishedAt,
        CancellationToken cancellationToken)
    {
        var parsedOutcome = Enum.Parse<AssignmentOutcome>(outcome, ignoreCase: true);
        var master = await masters.FindTrackedAsync(masterId, cancellationToken);
        var isNewMaster = master is null;
        master ??= Master.Create(masterId, finishedAt);

        if (master.HasFinishedAssignment(requestId))
        {
            logger.LogInformation("Request {RequestId} of master {MasterId} is already finished", requestId, masterId);
            return;
        }

        if (!master.HasActiveAssignment(requestId))
        {
            // The acceptance has not arrived yet (events may arrive out of order) or was never seen by Dispatch:
            // the end is recorded, so a late acceptance does not occupy a slot.
            logger.LogInformation("Request {RequestId} of master {MasterId} finished before its acceptance was recorded", requestId, masterId);
        }

        switch (parsedOutcome)
        {
            case AssignmentOutcome.Completed:
                master.Complete(requestId, finishedAt);
                break;
            case AssignmentOutcome.NoShow:
                master.RecordNoShow(requestId, finishedAt);
                break;
            case AssignmentOutcome.CancelledByClient:
                master.ReleaseAfterCancellation(requestId, finishedAt);
                break;
            case AssignmentOutcome.RefusedByMaster:
                var policy = await policies.GetEffectiveAsync(finishedAt, cancellationToken);
                master.ReleaseAfterRefusal(requestId, policy, finishedAt);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(outcome), outcome, "Outcome is unknown.");
        }

        if (isNewMaster)
        {
            await masters.CreateAsync(master, cancellationToken);
        }
        else
        {
            await masters.UpdateAsync(master, cancellationToken);
        }

        logger.LogInformation("Request {RequestId} of master {MasterId} finished as {Outcome}", requestId, masterId, parsedOutcome);
    }

    /// <inheritdoc />
    public async Task ApplyMeasureAsync(
        Guid masterId,
        Guid measureId,
        IReadOnlyCollection<string> kinds,
        DateTimeOffset startsAt,
        DateTimeOffset? endsAt,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(kinds);

        var master = await masters.FindTrackedAsync(masterId, cancellationToken);
        var isNewMaster = master is null;
        master ??= Master.Create(masterId, startsAt);

        var newKinds = kinds
            .Select(kind => Enum.Parse<MeasureKind>(kind, ignoreCase: true))
            .Distinct()
            .Where(kind => !master.Measures.Any(measure => measure.Id == measureId && measure.Kind == kind))
            .ToList();

        if (newKinds.Count == 0)
        {
            return;
        }

        foreach (var kind in newKinds)
        {
            master.ApplyMeasure(measureId, kind, startsAt, endsAt);
        }

        if (isNewMaster)
        {
            await masters.CreateAsync(master, cancellationToken);
        }
        else
        {
            await masters.UpdateAsync(master, cancellationToken);
        }

        logger.LogInformation("Measure {MeasureId} applied to master {MasterId}", measureId, masterId);
    }

    /// <inheritdoc />
    public async Task LiftMeasureAsync(
        Guid masterId,
        Guid measureId,
        DateTimeOffset liftedAt,
        CancellationToken cancellationToken)
    {
        var master = await masters.FindTrackedAsync(masterId, cancellationToken);

        if (master is null || !master.HasMeasure(measureId))
        {
            return;
        }

        master.LiftMeasure(measureId, liftedAt);
        await masters.UpdateAsync(master, cancellationToken);

        logger.LogInformation("Measure {MeasureId} of master {MasterId} lifted", measureId, masterId);
    }

    /// <inheritdoc />
    public async Task<MasterDispatchResponse> ConfirmStepUpAsync(
        Guid masterId,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var master = await masters.FindTrackedAsync(masterId, cancellationToken)
            ?? throw RepositoryExtensions.MasterNotFound(masterId);

        master.ConfirmStepUp(now);
        await masters.UpdateAsync(master, cancellationToken);

        logger.LogInformation("Step-up verification of master {MasterId} confirmed", masterId);

        var policy = await policies.GetEffectiveAsync(now, cancellationToken);
        return master.ToResponse(policy, now);
    }
}