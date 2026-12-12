using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NoMoreTears.Modules.Trust.Applications.Services.Abstractions;
using NoMoreTears.Modules.Trust.Applications.Services.Extensions;
using NoMoreTears.Modules.Trust.Applications.Services.Mappings;
using NoMoreTears.Modules.Trust.Contracts.Responses;
using NoMoreTears.Modules.Trust.Domain;
using NoMoreTears.Modules.Trust.Domain.Aggregates;
using NoMoreTears.Modules.Trust.Domain.Enums;
using NoMoreTears.Modules.Trust.Domain.ValueObjects;
using NoMoreTears.Shared.Postgres.Abstractions.Repositories;

namespace NoMoreTears.Modules.Trust.Applications.Services;

/// <inheritdoc />
public sealed class ReputationService(
    IRepository<Reputation, Guid> reputations,
    IRepository<Review, Guid> reviews,
    IRepository<RequestRecord, Guid> records,
    TimeProvider timeProvider,
    ILogger<ReputationService> logger) : IReputationService
{
    private const string AdvisoryLockSql = "SELECT pg_advisory_xact_lock({0})";

    // Several instances of the background jobs take the lock, so a batch is processed once.
    private const long ReputationLockKey = 0x5452_5553_5452_4550;

    // C while the platform has no verified reviews over the period: a benevolent prior, so newcomers start at 0.8.
    private const double DefaultPlatformAverageRating = 4;

    // Review weights and the 90-day indicators change with time, so reputations older than this are recalculated.
    private static readonly TimeSpan RecalculationAge = TimeSpan.FromDays(1);

    /// <inheritdoc />
    public async Task<MasterProfileResponse> GetProfileAsync(
        Guid masterId,
        CancellationToken cancellationToken)
    {
        var reputation = await reputations
            .AsQueryable()
            .AsNoTracking()
            .FirstOrDefaultAsync(found => found.Id == masterId, cancellationToken)
            ?? throw RepositoryExtensions.NotFound("Master '{0}' is unknown to Trust.", masterId);

        return reputation.ToResponse();
    }

    /// <inheritdoc />
    public async Task<MasterProfileResponse> RegisterAsync(
        Guid masterId,
        DateTimeOffset registeredAt,
        CancellationToken cancellationToken)
    {
        var existing = await reputations
            .AsQueryable()
            .AsNoTracking()
            .FirstOrDefaultAsync(found => found.Id == masterId, cancellationToken);

        if (existing is not null)
        {
            return existing.ToResponse();
        }

        var now = timeProvider.GetUtcNow();
        var reputation = Reputation.Create(masterId, registeredAt);
        await CalculateAsync(reputation, now, await PlatformAverageAsync(now, cancellationToken), cancellationToken);
        await reputations.CreateAsync(reputation, cancellationToken);

        logger.LogInformation("Reputation of master {MasterId} registered", masterId);

        return reputation.ToResponse();
    }

    /// <inheritdoc />
    public async Task<MasterProfileResponse> RecalculateAsync(
        Guid masterId,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var reputation = await reputations
            .AsQueryable()
            .FirstOrDefaultAsync(found => found.Id == masterId, cancellationToken);
        var platformAverage = await PlatformAverageAsync(now, cancellationToken);

        if (reputation is null)
        {
            // An event of Requests can come before the profile event of Masters.
            reputation = Reputation.Create(masterId, now);
            await CalculateAsync(reputation, now, platformAverage, cancellationToken);
            await reputations.CreateAsync(reputation, cancellationToken);
        }
        else
        {
            await CalculateAsync(reputation, now, platformAverage, cancellationToken);
            await reputations.UpdateAsync(reputation, cancellationToken);
        }

        logger.LogInformation("Reputation of master {MasterId} recalculated: {Score}", masterId, reputation.Score);

        return reputation.ToResponse();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<MasterProfileResponse>> RecalculateStaleAsync(
        int batchSize,
        CancellationToken cancellationToken)
    {
        await reputations.ExecuteRawSqlAsync(AdvisoryLockSql, cancellationToken, ReputationLockKey);

        var now = timeProvider.GetUtcNow();
        var staleBefore = now - RecalculationAge;
        var stale = await reputations
            .AsQueryable()
            .Where(reputation => reputation.CalculatedAt == null || reputation.CalculatedAt < staleBefore)
            .OrderBy(reputation => reputation.CalculatedAt)
            .Take(batchSize)
            .ToListAsync(cancellationToken);

        // C is the same for every master of the batch, so it is calculated once.
        var platformAverage = stale.Count > 0 ? await PlatformAverageAsync(now, cancellationToken) : DefaultPlatformAverageRating;

        foreach (var reputation in stale)
        {
            await CalculateAsync(reputation, now, platformAverage, cancellationToken);
        }

        if (stale.Count > 0)
        {
            await reputations.UpdateManyAsync([.. stale], cancellationToken);
        }

        return [.. stale.Select(reputation => reputation.ToResponse())];
    }

    // C: the average rating of the verified reviews of the platform over the reliability period.
    private async Task<double> PlatformAverageAsync(
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var since = now - TrustRules.ReliabilityPeriod;

        return await reviews
            .AsQueryable()
            .Where(review => review.Status == ReviewStatus.Active && review.Weight > 0 && review.CreatedAt >= since)
            .AverageAsync(review => (double?)review.Rating.Value, cancellationToken)
            ?? DefaultPlatformAverageRating;
    }

    private async Task CalculateAsync(
        Reputation reputation,
        DateTimeOffset now,
        double platformAverage,
        CancellationToken cancellationToken)
    {
        var since = now - TrustRules.ReliabilityPeriod;

        var masterReviews = await reviews
            .AsQueryable()
            .AsNoTracking()
            .Where(review => review.MasterId == reputation.Id && review.Status == ReviewStatus.Active && review.Weight > 0)
            .ToListAsync(cancellationToken);

        // Cancellations by the client after the acceptance do not lower the reliability of the master.
        var recentOutcomes = await records
            .AsQueryable()
            .Where(record => record.MasterId == reputation.Id
                && record.AcceptedAt >= since
                && record.Outcome != RequestOutcome.CancelledByClient)
            .Select(record => record.Outcome)
            .ToListAsync(cancellationToken);

        var completedTotal = await records
            .AsQueryable()
            .CountAsync(record => record.MasterId == reputation.Id && record.Outcome == RequestOutcome.Completed, cancellationToken);

        var reliability = ReliabilityIndicators.Of(
            recentOutcomes.Count,
            recentOutcomes.Count(outcome => outcome == RequestOutcome.Completed),
            recentOutcomes.Count(outcome => outcome == RequestOutcome.NoShow),
            completedTotal);

        reputation.Recalculate(masterReviews, platformAverage, reliability, now);
    }
}