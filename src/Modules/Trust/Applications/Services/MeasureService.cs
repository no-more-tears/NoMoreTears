using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NoMoreTears.Modules.Trust.Applications.Services.Abstractions;
using NoMoreTears.Modules.Trust.Applications.Services.Extensions;
using NoMoreTears.Modules.Trust.Applications.Services.Mappings;
using NoMoreTears.Modules.Trust.Applications.Services.Results;
using NoMoreTears.Modules.Trust.Contracts.Responses;
using NoMoreTears.Modules.Trust.Domain.Aggregates;
using NoMoreTears.Modules.Trust.Domain.Enums;
using NoMoreTears.Modules.Trust.Domain.ValueObjects;
using NoMoreTears.Shared.Common.Pagination;
using NoMoreTears.Shared.Postgres.Abstractions.Repositories;

namespace NoMoreTears.Modules.Trust.Applications.Services;

/// <inheritdoc />
public sealed class MeasureService(
    IRepository<TemporaryMeasure, Guid> measures,
    TimeProvider timeProvider,
    ILogger<MeasureService> logger) : IMeasureService
{
    private const string AdvisoryLockSql = "SELECT pg_advisory_xact_lock({0})";

    // Several instances of the background jobs take the lock, so a batch is processed once.
    private const long MeasureReviewLockKey = 0x5452_5553_544D_5352;

    /// <inheritdoc />
    public Task<PagedResponse<MeasureResponse>> GetOwnPageAsync(
        Guid userId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        return measures
            .AsQueryable()
            .AsNoTracking()
            .Where(measure => measure.Subject.UserId == userId)
            .OrderByDescending(measure => measure.StartsAt)
            .ThenByDescending(measure => measure.Id)
            .ToPageAsync(pageNumber, pageSize, measure => measure.ToResponse(now), cancellationToken);
    }

    /// <inheritdoc />
    public async Task<MeasureResponse> ContestAsync(
        Guid userId,
        Guid measureId,
        string statement,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var measure = await measures.GetTrackedAsync(measureId, cancellationToken);

        // A user who is not the subject gets 404, so the measure of another user is not disclosed.
        if (measure.Subject.UserId != userId)
        {
            throw RepositoryExtensions.MeasureNotFound(measureId);
        }

        measure.SubmitContest(measure.Subject, Statement.Of(statement), now);
        await measures.UpdateAsync(measure, cancellationToken);

        logger.LogInformation("Temporary measure {MeasureId} contested", measureId);

        return measure.ToResponse(now);
    }

    /// <inheritdoc />
    public Task<PagedResponse<MeasureResponse>> GetPageAsync(
        string? status,
        string? rule,
        Guid? subjectId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var statusFilter = RepositoryExtensions.ParseFilter<MeasureStatus>(status, "Measure status '{0}' is unknown.");
        var ruleFilter = RepositoryExtensions.ParseFilter<AutomaticRule>(rule, "Automatic rule '{0}' is unknown.");
        var query = measures.AsQueryable().AsNoTracking();

        if (statusFilter is { } chosenStatus)
        {
            query = query.Where(measure => measure.Status == chosenStatus);
        }

        if (ruleFilter is { } chosenRule)
        {
            query = query.Where(measure => measure.Rule == chosenRule);
        }

        if (subjectId is { } chosenSubject)
        {
            query = query.Where(measure => measure.Subject.UserId == chosenSubject);
        }

        return query
            .OrderBy(measure => measure.ReviewDue)
            .ThenBy(measure => measure.Id)
            .ToPageAsync(pageNumber, pageSize, measure => measure.ToResponse(now), cancellationToken);
    }

    /// <inheritdoc />
    public async Task<MeasureResponse> GetAsync(
        Guid measureId,
        CancellationToken cancellationToken)
    {
        var measure = await measures
            .AsQueryable()
            .AsNoTracking()
            .FirstOrDefaultAsync(found => found.Id == measureId, cancellationToken)
            ?? throw RepositoryExtensions.MeasureNotFound(measureId);

        return measure.ToResponse(timeProvider.GetUtcNow());
    }

    /// <inheritdoc />
    public async Task<MeasureResponse> ConfirmAsync(
        Guid reviewerId,
        bool asAdministrator,
        Guid measureId,
        string justification,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var measure = await measures.GetTrackedAsync(measureId, cancellationToken);

        measure.Confirm(ReviewerOf(reviewerId, asAdministrator), Justification.Of(justification), now);
        await measures.UpdateAsync(measure, cancellationToken);

        logger.LogInformation("Temporary measure {MeasureId} confirmed", measureId);

        return measure.ToResponse(now);
    }

    /// <inheritdoc />
    public async Task<MeasureResponse> LiftAsync(
        Guid reviewerId,
        bool asAdministrator,
        Guid measureId,
        string justification,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var measure = await measures.GetTrackedAsync(measureId, cancellationToken);

        measure.Lift(ReviewerOf(reviewerId, asAdministrator), Justification.Of(justification), now);
        await measures.UpdateAsync(measure, cancellationToken);

        logger.LogInformation("Temporary measure {MeasureId} lifted", measureId);

        return measure.ToResponse(now);
    }

    /// <inheritdoc />
    public async Task<MeasureProcessingResult> ProcessDueAsync(
        int batchSize,
        CancellationToken cancellationToken)
    {
        await measures.ExecuteRawSqlAsync(AdvisoryLockSql, cancellationToken, MeasureReviewLockKey);

        var now = timeProvider.GetUtcNow();
        var due = await measures
            .AsQueryable()
            .Where(measure => (measure.Status == MeasureStatus.PendingReview && measure.ReviewDue <= now)
                || ((measure.Status == MeasureStatus.PendingReview
                        || measure.Status == MeasureStatus.Escalated
                        || measure.Status == MeasureStatus.Confirmed)
                    && measure.ExpiresAt != null
                    && measure.ExpiresAt <= now))
            .OrderBy(measure => measure.ReviewDue)
            .Take(batchSize)
            .ToListAsync(cancellationToken);

        var expired = new List<TemporaryMeasure>();

        foreach (var measure in due)
        {
            if (measure.ExpiresAt is { } expiresAt && expiresAt <= now)
            {
                measure.Expire(now);
                expired.Add(measure);
            }
            else
            {
                // Section 4.2: a measure not reviewed by a human in time goes to PlatformAdministrator.
                measure.Escalate(now);
                logger.LogWarning("Temporary measure {MeasureId} escalated to PlatformAdministrator", measure.Id);
            }
        }

        if (due.Count > 0)
        {
            await measures.UpdateManyAsync([.. due], cancellationToken);
        }

        return new MeasureProcessingResult(due.Count, [.. expired.Select(measure => measure.ToResponse(now))]);
    }

    private static Actor ReviewerOf(Guid reviewerId, bool asAdministrator) =>
        Actor.Of(asAdministrator ? ActorRole.PlatformAdministrator : ActorRole.PlatformSupport, reviewerId);
}