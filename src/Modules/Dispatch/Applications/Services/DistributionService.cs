using System.Buffers.Binary;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NoMoreTears.Modules.Dispatch.Applications.Services.Abstractions;
using NoMoreTears.Modules.Dispatch.Applications.Services.Extensions;
using NoMoreTears.Modules.Dispatch.Applications.Services.Mappings;
using NoMoreTears.Modules.Dispatch.Applications.Services.Results;
using NoMoreTears.Modules.Dispatch.Contracts.Responses;
using NoMoreTears.Modules.Dispatch.Domain;
using NoMoreTears.Modules.Dispatch.Domain.Aggregates;
using NoMoreTears.Modules.Dispatch.Domain.Enums;
using NoMoreTears.Modules.Dispatch.Domain.ValueObjects;
using NoMoreTears.Shared.Common.Pagination;
using NoMoreTears.Shared.Postgres.Abstractions.Repositories;

namespace NoMoreTears.Modules.Dispatch.Applications.Services;

/// <summary>
///     Distribution of published requests to the feeds of masters in waves. Wave advances take a transaction-level
///     advisory lock, so several instances of the background jobs never open the same wave twice. Planning,
///     acceptance and withdrawal of one request take a transaction-level advisory lock of that request, so
///     a publication and an acceptance processed at the same time cannot both miss each other.
/// </summary>
public sealed class DistributionService(
    IRepository<Distribution, Guid> distributions,
    IRepository<Master, Guid> masters,
    IRepository<DispatchPolicy, Guid> policies,
    TimeProvider timeProvider,
    ILogger<DistributionService> logger) : IDistributionService
{
    private const string WaveAdvanceLockSql = "SELECT pg_advisory_xact_lock({0})";
    private const long WaveAdvanceLockKey = 0x4449_5350_5741_5645;

    // The two-key form of advisory locks does not overlap with the single-key form used by the wave advance.
    private const string RequestLockSql = "SELECT pg_advisory_xact_lock({0}, {1})";
    private const int RequestLockNamespace = 0x4453_5251;

    /// <inheritdoc />
    public async Task<WaveOffer?> PlanAsync(
        Guid requestId,
        int publicationNumber,
        Guid categoryId,
        double latitude,
        double longitude,
        DateTimeOffset publishedAt,
        DateTimeOffset acceptanceDeadline,
        CancellationToken cancellationToken)
    {
        var location = Coordinates.Of(latitude, longitude);

        await LockRequestAsync(requestId, cancellationToken);

        if (await masters.IsAcceptedSinceAsync(requestId, publishedAt, cancellationToken))
        {
            logger.LogInformation("Publication {PublicationNumber} of request {RequestId} is already accepted, not distributed", publicationNumber, requestId);
            return null;
        }

        return await PlanCoreAsync(requestId, publicationNumber, categoryId, location, acceptanceDeadline, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<WaveOffer?> PlanExtensionAsync(
        Guid requestId,
        DateTimeOffset extendedAt,
        DateTimeOffset acceptanceDeadline,
        CancellationToken cancellationToken)
    {
        await LockRequestAsync(requestId, cancellationToken);

        var latest = await distributions.FindLatestForReadingAsync(requestId, cancellationToken);

        if (latest is null)
        {
            logger.LogWarning("Request {RequestId} was extended, but it was never distributed", requestId);
            return null;
        }

        if (await masters.IsAcceptedSinceAsync(requestId, extendedAt, cancellationToken))
        {
            logger.LogInformation("Extended request {RequestId} is already accepted, not distributed", requestId);
            return null;
        }

        return await PlanCoreAsync(
            requestId,
            latest.PublicationNumber,
            latest.CategoryId,
            latest.Location,
            acceptanceDeadline,
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task WithdrawAsync(
        Guid requestId,
        CancellationToken cancellationToken)
    {
        await LockRequestAsync(requestId, cancellationToken);

        var distribution = await distributions.FindOpenTrackedAsync(requestId, cancellationToken);

        if (distribution is null)
        {
            return;
        }

        distribution.Withdraw(timeProvider.GetUtcNow());
        await distributions.UpdateAsync(distribution, cancellationToken);

        logger.LogInformation("Distribution {DistributionId} of request {RequestId} withdrawn", distribution.Id, requestId);
    }

    /// <inheritdoc />
    public async Task<AcceptanceRecord> RecordAcceptanceAsync(
        Guid requestId,
        Guid masterId,
        DateTimeOffset acceptedAt,
        DateTimeOffset expectedArrivalAt,
        CancellationToken cancellationToken)
    {
        await LockRequestAsync(requestId, cancellationToken);

        var master = await masters.FindTrackedAsync(masterId, cancellationToken);
        var isNewMaster = master is null;
        master ??= Master.Create(masterId, acceptedAt);

        var distribution = await distributions.FindOpenTrackedAsync(requestId, cancellationToken);
        var isAutomationSuspected = false;

        if (distribution is null)
        {
            // Published before Dispatch knew the request, or the publication event has not arrived yet.
            master.TakeOn(requestId, acceptedAt);
        }
        else
        {
            isAutomationSuspected = distribution.RecordAcceptance(master, expectedArrivalAt, acceptedAt);
            await distributions.UpdateAsync(distribution, cancellationToken);
        }

        if (isNewMaster)
        {
            await masters.CreateAsync(master, cancellationToken);
        }
        else
        {
            await masters.UpdateAsync(master, cancellationToken);
        }

        if (isAutomationSuspected)
        {
            logger.LogWarning("Automation suspected for master {MasterId} after accepting request {RequestId}", masterId, requestId);
        }

        logger.LogInformation("Acceptance of request {RequestId} by master {MasterId} recorded", requestId, masterId);

        return new AcceptanceRecord(
            masterId,
            requestId,
            isAutomationSuspected,
            master.MedianReactionTime()?.TotalSeconds,
            DispatchRules.AutomationSampleSize,
            acceptedAt);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<WaveOffer>> AdvanceDueWavesAsync(
        int batchSize,
        CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(batchSize);

        await distributions.ExecuteRawSqlAsync(WaveAdvanceLockSql, cancellationToken, WaveAdvanceLockKey);

        var now = timeProvider.GetUtcNow();
        var due = await DueQuery(now).Take(batchSize).ToListAsync(cancellationToken);

        if (due.Count == 0)
        {
            return [];
        }

        var used = await policies.GetUsedByAsync(due, cancellationToken);
        var pending = new Queue<Distribution>(due);
        var advanced = new List<(Distribution Distribution, DistributionResponse Response)>();

        // Each distribution is saved on its own. A distribution changed meanwhile (accepted or withdrawn) fails the
        // xmin check; EF rolls the transaction back to the savepoint it creates before every SaveChanges, so the
        // waves already opened stay, and the tracker is cleared and the rest of the batch is loaded again.
        while (pending.TryDequeue(out var distribution))
        {
            distribution.AdvanceWave(used[distribution.PolicyId], now);

            try
            {
                await distributions.UpdateAsync(distribution, cancellationToken);
                advanced.Add((distribution, distribution.ToResponse(used[distribution.PolicyId])));
            }
            catch (DbUpdateConcurrencyException exception)
            {
                logger.LogInformation("Distribution {DistributionId} changed while its wave was advanced, skipped", distribution.Id);

                if (exception.Entries.Count > 0)
                {
                    exception.Entries[0].Context.ChangeTracker.Clear();
                }

                var remainingIds = pending.Select(remaining => remaining.Id).ToList();
                pending = new Queue<Distribution>(await DueQuery(now)
                    .Where(remaining => remainingIds.Contains(remaining.Id))
                    .ToListAsync(cancellationToken));
            }
        }

        if (advanced.Count == 0)
        {
            return [];
        }

        var policy = await policies.GetEffectiveAsync(now, cancellationToken);
        var waveMasterIds = advanced.SelectMany(wave => wave.Distribution.MastersOfCurrentWave()).Distinct().ToList();
        var waveMasters = await masters
            .AsQueryable()
            .AsNoTracking()
            .Where(master => waveMasterIds.Contains(master.Id))
            .ToDictionaryAsync(master => master.Id, cancellationToken);

        logger.LogInformation("{Count} distributions advanced to the next wave", advanced.Count);

        return
        [
            .. advanced.Select(wave => new WaveOffer(
                wave.Response,
                OfferableNow(wave.Distribution, waveMasters, policy, now)))
        ];
    }

    /// <inheritdoc />
    public async Task<DistributionResponse> GetAsync(
        Guid distributionId,
        CancellationToken cancellationToken)
    {
        var distribution = await distributions.GetForReadingAsync(distributionId, cancellationToken);
        var policy = await policies.GetForReadingAsync(distribution.PolicyId, cancellationToken);

        return distribution.ToResponse(policy);
    }

    /// <inheritdoc />
    public async Task<PagedResponse<DistributionSummaryResponse>> GetPageAsync(
        Guid? requestId,
        Guid? masterId,
        string? status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var statusFilter = RepositoryExtensions.ParseStatus(status);
        var query = distributions.AsQueryable().AsNoTracking();

        if (requestId is { } chosenRequestId)
        {
            query = query.Where(distribution => distribution.RequestId == chosenRequestId);
        }

        if (masterId is { } chosenMasterId)
        {
            query = query.Where(distribution => distribution.Candidates.Any(candidate => candidate.MasterId == chosenMasterId));
        }

        if (statusFilter is { } chosenStatus)
        {
            query = query.Where(distribution => distribution.Status == chosenStatus);
        }

        var totalCount = await query.LongCountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(distribution => distribution.CreatedAt)
            .ThenByDescending(distribution => distribution.Id)
            .Skip(PagedResponse<DistributionSummaryResponse>.Offset(pageNumber, pageSize))
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResponse<DistributionSummaryResponse>(
            [.. items.Select(distribution => distribution.ToSummary())],
            pageNumber,
            pageSize,
            totalCount);
    }

    private static List<Guid> OfferableNow(
        Distribution distribution,
        Dictionary<Guid, Master> waveMasters,
        DispatchPolicy policy,
        DateTimeOffset now)
    {
        return
        [
            .. distribution.MastersOfCurrentWave()
                .Where(masterId => waveMasters.TryGetValue(masterId, out var master)
                    && master.CanBeOfferedAt(distribution.CategoryId, distribution.Location, policy, now))
        ];
    }

    private static int RequestLockKey(Guid requestId)
    {
        Span<byte> bytes = stackalloc byte[16];
        _ = requestId.TryWriteBytes(bytes);

        return BinaryPrimitives.ReadInt32LittleEndian(bytes)
            ^ BinaryPrimitives.ReadInt32LittleEndian(bytes[4..])
            ^ BinaryPrimitives.ReadInt32LittleEndian(bytes[8..])
            ^ BinaryPrimitives.ReadInt32LittleEndian(bytes[12..]);
    }

    private Task LockRequestAsync(
        Guid requestId,
        CancellationToken cancellationToken)
    {
        // Released at the end of the transaction of the command (TransactionalBehavior or the consumer outbox).
        return distributions.ExecuteRawSqlAsync(RequestLockSql, cancellationToken, RequestLockNamespace, RequestLockKey(requestId));
    }

    private IQueryable<Distribution> DueQuery(DateTimeOffset now)
    {
        return distributions
            .AsQueryable()
            .Where(distribution => distribution.Status == DistributionStatus.Open && distribution.NextWaveAt <= now)
            .OrderBy(distribution => distribution.NextWaveAt);
    }

    private async Task<WaveOffer?> PlanCoreAsync(
        Guid requestId,
        int publicationNumber,
        Guid categoryId,
        Coordinates location,
        DateTimeOffset acceptanceDeadline,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        if (acceptanceDeadline <= now)
        {
            logger.LogInformation("Request {RequestId} is not distributed, its acceptance deadline has passed", requestId);
            return null;
        }

        var policy = await policies.GetEffectiveAsync(now, cancellationToken);

        // A new publication replaces the previous one, if its withdrawal has not arrived yet.
        var previous = await distributions.FindOpenTrackedAsync(requestId, cancellationToken);

        if (previous is not null)
        {
            previous.Withdraw(now);
            await distributions.UpdateAsync(previous, cancellationToken);
        }

        // Candidates are planned from what does not change during the acceptance period (category and zone).
        // Availability, schedule, suspension and load are checked whenever the request is announced or shown.
        var possibleCandidates = await masters.GetPossibleCandidatesAsync(categoryId, cancellationToken);
        var servable = possibleCandidates
            .Where(master => master.CanServe(categoryId, location))
            .ToDictionary(master => master.Id);

        var distribution = Distribution.Create(
            requestId,
            publicationNumber,
            categoryId,
            location,
            acceptanceDeadline,
            policy,
            [.. servable.Values.Select(master => master.ProfileFor(location, now))],
            now);

        await distributions.CreateAsync(distribution, cancellationToken);

        var offeredNow = OfferableNow(distribution, servable, policy, now);

        logger.LogInformation(
            "Request {RequestId} distributed to {CandidatesCount} candidates, wave 1 offered to {OfferedCount}, {ReachableCount} of them can take it now",
            requestId,
            distribution.Candidates.Count,
            distribution.MastersOfCurrentWave().Count,
            offeredNow.Count);

        return new WaveOffer(distribution.ToResponse(policy), offeredNow);
    }
}
