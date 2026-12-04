using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NoMoreTears.Modules.Trust.Applications.Services.Abstractions;
using NoMoreTears.Modules.Trust.Applications.Services.Configuration;
using NoMoreTears.Modules.Trust.Applications.Services.Extensions;
using NoMoreTears.Modules.Trust.Applications.Services.Files;
using NoMoreTears.Modules.Trust.Applications.Services.Mappings;
using NoMoreTears.Modules.Trust.Applications.Services.Results;
using NoMoreTears.Modules.Trust.Contracts.Responses;
using NoMoreTears.Modules.Trust.Domain;
using NoMoreTears.Modules.Trust.Domain.Aggregates;
using NoMoreTears.Modules.Trust.Domain.Enums;
using NoMoreTears.Modules.Trust.Domain.ValueObjects;
using NoMoreTears.Shared.Common.Exceptions.Client;
using NoMoreTears.Shared.Common.Pagination;
using NoMoreTears.Shared.FileStorage.Abstractions;
using NoMoreTears.Shared.FileStorage.Exceptions;
using NoMoreTears.Shared.Postgres.Abstractions.Repositories;

namespace NoMoreTears.Modules.Trust.Applications.Services;

/// <inheritdoc />
public sealed class IncidentService(
    IRepository<Incident, Guid> incidents,
    IRepository<RequestRecord, Guid> records,
    IRepository<Review, Guid> reviews,
    IRepository<EvidenceUpload, Guid> uploads,
    IRepository<Sanction, Guid> sanctions,
    IRepository<TemporaryMeasure, Guid> measures,
    IFileStorage fileStorage,
    IOptions<TrustStorageOptions> storageOptions,
    TimeProvider timeProvider,
    ILogger<IncidentService> logger) : IIncidentService
{
    private const string AdvisoryLockSql = "SELECT pg_advisory_xact_lock({0})";

    // Several instances of the background jobs take the lock, so a batch is processed once.
    private const long IncidentClosingLockKey = 0x5452_5553_5443_4C53;

    private readonly TrustStorageOptions _storage = storageOptions.Value;

    /// <inheritdoc />
    public async Task<IncidentResult> SubmitComplaintAsync(
        Guid userId,
        Guid requestId,
        Guid? subjectId,
        string statement,
        IReadOnlyList<Guid>? fileIds,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        // A republished request has an acceptance per master: the complainant names the counterparty,
        // otherwise the latest acceptance is meant.
        var record = subjectId is { } counterpartyId
            ? await records.FindLatestOfPairAsync(requestId, userId, counterpartyId, cancellationToken)
                ?? throw RepositoryExtensions.NotFound("Request '{0}' has no acceptance with the chosen participant.", requestId)
            : await records.FindLatestAsync(requestId, cancellationToken)
                ?? throw RepositoryExtensions.RequestNotFound(requestId);
        var complainant = record.PartyOf(userId)
            ?? throw new ForbiddenException("Only a participant of the request can complain.");

        if (await incidents.FindOpenForRequestAsync(requestId, cancellationToken) is not null)
        {
            throw new ConflictException(string.Format(
                CultureInfo.InvariantCulture,
                "Request '{0}' already has an open incident.",
                requestId));
        }

        var rejectedComplaints = await CountRejectedComplaintsAsync(complainant, now, cancellationToken);
        var files = await uploads.GetAttachableAsync(fileIds, cancellationToken);
        var incident = Incident.Create(
            record.ToSnapshot(),
            complainant,
            Statement.Of(statement),
            [.. files.Select(upload => upload.File)],
            rejectedComplaints,
            now);

        foreach (var upload in files)
        {
            upload.AttachTo(incident.Id, userId, now);
        }

        // Only the review of the master of this acceptance is disputed, not the review of another master of the request.
        var review = await reviews
            .AsQueryable()
            .FirstOrDefaultAsync(
                found => found.RequestId == requestId && found.MasterId == record.MasterId && found.Status == ReviewStatus.Active,
                cancellationToken);

        review?.Freeze(incident.Id, now);

        await incidents.CreateAsync(incident, cancellationToken);
        await SaveUploadsAsync(files, cancellationToken);

        if (review is not null)
        {
            await reviews.UpdateAsync(review, cancellationToken);
        }

        logger.LogInformation("Complaint incident {IncidentId} about request {RequestId} opened", incident.Id, requestId);

        return new IncidentResult(incident.ToResponse(now, userId), [], review?.MasterId);
    }

    /// <inheritdoc />
    public async Task<IncidentResponse> SubmitEvidenceAsync(
        Guid userId,
        Guid incidentId,
        string statement,
        IReadOnlyList<Guid>? fileIds,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var incident = await incidents.GetTrackedAsync(incidentId, cancellationToken);
        var party = PartyOf(incident, userId);
        var files = await uploads.GetAttachableAsync(fileIds, cancellationToken);

        foreach (var upload in files)
        {
            upload.AttachTo(incident.Id, userId, now);
        }

        incident.SubmitEvidence(party, Statement.Of(statement), [.. files.Select(upload => upload.File)], now);

        await incidents.UpdateAsync(incident, cancellationToken);
        await SaveUploadsAsync(files, cancellationToken);

        return incident.ToResponse(now, userId);
    }

    /// <inheritdoc />
    public async Task<IncidentResponse> SubmitAppealAsync(
        Guid userId,
        Guid incidentId,
        string statement,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var incident = await incidents.GetTrackedAsync(incidentId, cancellationToken);

        incident.SubmitAppeal(PartyOf(incident, userId), Statement.Of(statement), now);
        await incidents.UpdateAsync(incident, cancellationToken);

        logger.LogInformation("Decision of incident {IncidentId} appealed", incidentId);

        return incident.ToResponse(now, userId);
    }

    /// <inheritdoc />
    public Task<PagedResponse<IncidentSummaryResponse>> GetOwnPageAsync(
        Guid userId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        return incidents
            .AsQueryable()
            .AsNoTracking()
            .Where(incident => incident.Subject.UserId == userId || incident.Complainant!.UserId == userId)
            .OrderByDescending(incident => incident.OpenedAt)
            .ThenByDescending(incident => incident.Id)
            .ToPageAsync(pageNumber, pageSize, incident => incident.ToSummaryResponse(now), cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IncidentResponse> GetOwnAsync(
        Guid userId,
        Guid incidentId,
        CancellationToken cancellationToken)
    {
        var incident = await incidents.GetForReadingAsync(incidentId, cancellationToken);
        PartyOf(incident, userId);

        return incident.ToResponse(timeProvider.GetUtcNow(), userId);
    }

    /// <inheritdoc />
    public Task<PagedResponse<IncidentSummaryResponse>> GetPageAsync(
        string? status,
        string? kind,
        Guid? participantId,
        Guid? requestId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var statusFilter = RepositoryExtensions.ParseFilter<IncidentStatus>(status, "Incident status '{0}' is unknown.");
        var kindFilter = RepositoryExtensions.ParseFilter<IncidentKind>(kind, "Incident kind '{0}' is unknown.");
        var query = incidents.AsQueryable().AsNoTracking();

        if (statusFilter is { } chosenStatus)
        {
            query = query.Where(incident => incident.Status == chosenStatus);
        }

        if (kindFilter is { } chosenKind)
        {
            query = query.Where(incident => incident.Kind == chosenKind);
        }

        if (participantId is { } chosenParticipant)
        {
            query = query.Where(incident => incident.Subject.UserId == chosenParticipant
                || incident.Complainant!.UserId == chosenParticipant);
        }

        if (requestId is { } chosenRequest)
        {
            query = query.Where(incident => incident.RequestId == chosenRequest);
        }

        // FR-TRS-11: complaints of participants with rejected complaints have a lower priority.
        return query
            .OrderBy(incident => incident.Priority == IncidentPriority.Low)
            .ThenBy(incident => incident.DecisionDue)
            .ThenBy(incident => incident.Id)
            .ToPageAsync(pageNumber, pageSize, incident => incident.ToSummaryResponse(now), cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IncidentCaseResponse> GetCaseAsync(
        Guid incidentId,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var incident = await incidents.GetForReadingAsync(incidentId, cancellationToken);
        var subject = incident.Subject;

        var subjectMeasures = await measures
            .AsQueryable()
            .AsNoTracking()
            .Where(measure => measure.Subject.Role == subject.Role && measure.Subject.UserId == subject.UserId)
            .OrderByDescending(measure => measure.StartsAt)
            .ToListAsync(cancellationToken);

        var subjectSanctions = await sanctions
            .OfSubject(subject)
            .AsNoTracking()
            .OrderByDescending(sanction => sanction.ImposedAt)
            .ToListAsync(cancellationToken);

        // Section 4.2: the arbiter sees all measures in force when reviewing an incident.
        return new IncidentCaseResponse(
            incident.ToResponse(now),
            [.. subjectMeasures.Where(measure => measure.IsActiveAt(now)).Select(measure => measure.ToResponse(now))],
            [.. subjectSanctions.Select(sanction => sanction.ToResponse(now))]);
    }

    /// <inheritdoc />
    public async Task<IncidentResponse> TakeIntoReviewAsync(
        Guid arbiterId,
        Guid incidentId,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var incident = await incidents.GetTrackedAsync(incidentId, cancellationToken);

        incident.TakeIntoReview(arbiterId, now);
        await incidents.UpdateAsync(incident, cancellationToken);

        return incident.ToResponse(now);
    }

    /// <inheritdoc />
    public async Task<IncidentResponse> DecideAsync(
        Guid arbiterId,
        bool asAdministrator,
        Guid incidentId,
        string outcome,
        string justification,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var decision = RepositoryExtensions.Parse<DecisionOutcome>(outcome, "Decision outcome '{0}' is unknown.");
        var incident = await incidents.GetTrackedAsync(incidentId, cancellationToken);
        var arbiter = Actor.Of(asAdministrator ? ActorRole.PlatformAdministrator : ActorRole.PlatformSupport, arbiterId);

        incident.Decide(arbiter, decision, Justification.Of(justification), now);
        await incidents.UpdateAsync(incident, cancellationToken);

        logger.LogInformation("Incident {IncidentId} decided: {Outcome}", incidentId, decision);

        return incident.ToResponse(now);
    }

    /// <inheritdoc />
    public async Task<IncidentResult> DecideAppealAsync(
        Guid administratorId,
        Guid incidentId,
        string outcome,
        string justification,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var appealOutcome = RepositoryExtensions.Parse<AppealOutcome>(outcome, "Appeal outcome '{0}' is unknown.");
        var reason = Justification.Of(justification);
        var incident = await incidents.GetTrackedAsync(incidentId, cancellationToken);

        incident.DecideAppeal(administratorId, appealOutcome, reason, now);

        var annulled = new List<Sanction>();
        var lifted = new List<Sanction>();

        if (!incident.IsViolationConfirmed)
        {
            // An overturned violation is no basis for the sanctions imposed by the incident: all of them are annulled,
            // also the expired ones, so they no longer raise the ladder. Only the ones still in force are lifted downstream.
            annulled = await sanctions
                .AsQueryable()
                .Where(sanction => sanction.IncidentId == incident.Id && sanction.LiftedAt == null)
                .ToListAsync(cancellationToken);

            var administrator = Actor.Of(ActorRole.PlatformAdministrator, administratorId);

            foreach (var sanction in annulled)
            {
                if (sanction.Annul(administrator, reason, now))
                {
                    lifted.Add(sanction);
                }
            }
        }

        var masterId = await SettleReviewsAsync(incident, now, cancellationToken);
        await incidents.UpdateAsync(incident, cancellationToken);

        if (annulled.Count > 0)
        {
            await sanctions.UpdateManyAsync([.. annulled], cancellationToken);
        }

        logger.LogInformation("Appeal of incident {IncidentId} decided: {Outcome}", incidentId, appealOutcome);

        return new IncidentResult(incident.ToResponse(now), [.. lifted.Select(sanction => sanction.ToResponse(now))], masterId);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<IncidentResult>> CloseDueAsync(
        int batchSize,
        CancellationToken cancellationToken)
    {
        await incidents.ExecuteRawSqlAsync(AdvisoryLockSql, cancellationToken, IncidentClosingLockKey);

        var now = timeProvider.GetUtcNow();
        var due = await incidents
            .AsQueryable()
            .Where(incident => incident.Status == IncidentStatus.Decided && incident.AppealDeadline < now)
            .OrderBy(incident => incident.AppealDeadline)
            .Take(batchSize)
            .ToListAsync(cancellationToken);

        var results = new List<IncidentResult>(due.Count);

        foreach (var incident in due)
        {
            incident.Close(now);
            var masterId = await SettleReviewsAsync(incident, now, cancellationToken);
            await incidents.UpdateAsync(incident, cancellationToken);
            results.Add(new IncidentResult(incident.ToResponse(now), [], masterId));
        }

        return results;
    }

    /// <inheritdoc />
    public async Task<FileContentResponse> GetEvidenceFileAsync(
        Guid incidentId,
        Guid evidenceId,
        int fileIndex,
        CancellationToken cancellationToken)
    {
        var incident = await incidents.GetForReadingAsync(incidentId, cancellationToken);
        var evidence = incident.Evidence.FirstOrDefault(found => found.Id == evidenceId)
            ?? throw RepositoryExtensions.NotFound("Evidence '{0}' was not found.", evidenceId);

        if (fileIndex < 0 || fileIndex >= evidence.Files.Count)
        {
            throw new NotFoundException("The evidence file was not found.");
        }

        var file = evidence.Files[fileIndex];
        MemoryStream content;

        try
        {
            content = await fileStorage.DownloadFileAsync(_storage.EvidenceBucket, file.StorageKey, cancellationToken);
        }
        catch (FileNotFoundInStorageException)
        {
            throw new NotFoundException("The file was not found in the storage.");
        }

        return new FileContentResponse(
            content,
            file.ContentType,
            string.Create(CultureInfo.InvariantCulture, $"evidence-{evidenceId:N}-{fileIndex}{FileSignatures.ExtensionFor(file.ContentType)}"));
    }

    private async Task<int> CountRejectedComplaintsAsync(
        Party complainant,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var since = now - SignalRules.FalseComplaintsPeriod;
        var closed = await incidents
            .AsQueryable()
            .AsNoTracking()
            .Where(incident => incident.Kind == IncidentKind.Complaint
                && incident.Complainant!.Role == complainant.Role
                && incident.Complainant.UserId == complainant.UserId
                && incident.ClosedAt >= since)
            .ToListAsync(cancellationToken);

        return closed.Count(incident => incident.IsComplaintRejected);
    }

    // Reviews frozen by the incident return to the reputation, or are excluded after a confirmed manipulation.
    private async Task<Guid?> SettleReviewsAsync(
        Incident incident,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var frozen = await reviews
            .AsQueryable()
            .Where(review => review.IncidentId == incident.Id && review.Status == ReviewStatus.Frozen)
            .ToListAsync(cancellationToken);

        if (frozen.Count == 0)
        {
            return null;
        }

        var excludes = incident.Kind is IncidentKind.SelfBoosting or IncidentKind.RatingBurst && incident.IsViolationConfirmed;

        foreach (var review in frozen)
        {
            if (excludes)
            {
                review.Exclude(incident.Id, now);
            }
            else
            {
                review.Unfreeze(incident.Id, now);
            }
        }

        await reviews.UpdateManyAsync([.. frozen], cancellationToken);

        return frozen[0].MasterId;
    }

    private async Task SaveUploadsAsync(
        List<EvidenceUpload> files,
        CancellationToken cancellationToken)
    {
        if (files.Count > 0)
        {
            await uploads.UpdateManyAsync([.. files], cancellationToken);
        }
    }

    // A non-participant gets 404, so the existence of the incident is not disclosed.
    private static Party PartyOf(Incident incident, Guid userId)
    {
        if (incident.Subject.UserId == userId)
        {
            return incident.Subject;
        }

        return incident.Complainant is { } complainant && complainant.UserId == userId
            ? complainant
            : throw RepositoryExtensions.IncidentNotFound(incident.Id);
    }
}