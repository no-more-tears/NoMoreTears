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
///     advisory lock, so several instances of the background jobs never open the same wave twice.
/// </summary>
public sealed class DistributionService(
    IRepository<Distribution, Guid> distributions,
    IRepository<Master, Guid> masters,
    IRepository<DispatchPolicy, Guid> policies,
    TimeProvider timeProvider,
    ILogger<DistributionService> logger) : IDistributionService
{
    private const string AdvisoryLockSql = "SELECT pg_advisory_xact_lock({0})";
    private const long WaveAdvanceLockKey = 0x4449_5350_5741_5645;

    /// <inheritdoc />
    public async Task<DistributionResponse?> PlanAsync(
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

        if (await masters.IsAcceptedSinceAsync(requestId, publishedAt, cancellationToken))
        {
            logger.LogInformation("Publication {PublicationNumber} of request {RequestId} is already accepted, not distributed", publicationNumber, requestId);
            return null;
        }

        return await PlanCoreAsync(requestId, publicationNumber, categoryId, location, acceptanceDeadline, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<DistributionResponse?> PlanExtensionAsync(
        Guid requestId,
        DateTimeOffset extendedAt,
        DateTimeOffset acceptanceDeadline,
        CancellationToken cancellationToken)
    {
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
    public async Task<IReadOnlyList<DistributionResponse>> AdvanceDueWavesAsync(
        int batchSize,
        CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(batchSize);

        await distributions.ExecuteRawSqlAsync(AdvisoryLockSql, cancellationToken, WaveAdvanceLockKey);

        var now = timeProvider.GetUtcNow();
        var due = await distributions
            .AsQueryable()
            .Where(distribution => distribution.Status == DistributionStatus.Open && distribution.NextWaveAt <= now)
            .OrderBy(distribution => distribution.NextWaveAt)
            .Take(batchSize)
            .ToListAsync(cancellationToken);

        if (due.Count == 0)
        {
            return [];
        }

        var used = await policies.GetUsedByAsync(due, cancellationToken);

        foreach (var distribution in due)
        {
            distribution.AdvanceWave(used[distribution.PolicyId], now);
        }

        await distributions.UpdateManyAsync([.. due], cancellationToken);

        logger.LogInformation("{Count} distributions advanced to the next wave", due.Count);
        return [.. due.Select(distribution => distribution.ToResponse(used[distribution.PolicyId]))];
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

    private async Task<DistributionResponse?> PlanCoreAsync(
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

        var possibleCandidates = await masters.GetPossibleCandidatesAsync(categoryId, cancellationToken);
        var profiles = possibleCandidates
            .Where(master => master.IsEligibleFor(categoryId, location, now))
            .Select(master => master.ProfileFor(location, policy, now))
            .ToList();

        var distribution = Distribution.Create(
            requestId,
            publicationNumber,
            categoryId,
            location,
            acceptanceDeadline,
            policy,
            profiles,
            now);

        await distributions.CreateAsync(distribution, cancellationToken);

        logger.LogInformation(
            "Request {RequestId} distributed to {CandidatesCount} candidates, wave 1 offered to {OfferedCount}",
            requestId,
            distribution.Candidates.Count,
            distribution.MastersOfCurrentWave().Count);

        return distribution.ToResponse(policy);
    }
}