using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NoMoreTears.Modules.Trust.Applications.Services.Abstractions;
using NoMoreTears.Modules.Trust.Applications.Services.Extensions;
using NoMoreTears.Modules.Trust.Applications.Services.Mappings;
using NoMoreTears.Modules.Trust.Contracts.Responses;
using NoMoreTears.Modules.Trust.Domain.Aggregates;
using NoMoreTears.Modules.Trust.Domain.Enums;
using NoMoreTears.Modules.Trust.Domain.Exceptions;
using NoMoreTears.Modules.Trust.Domain.ValueObjects;
using NoMoreTears.Shared.Common.Exceptions.Client;
using NoMoreTears.Shared.Common.Pagination;
using NoMoreTears.Shared.Postgres.Abstractions.Repositories;

namespace NoMoreTears.Modules.Trust.Applications.Services;

/// <inheritdoc />
public sealed class SanctionService(
    IRepository<Sanction, Guid> sanctions,
    IRepository<Incident, Guid> incidents,
    TimeProvider timeProvider,
    ILogger<SanctionService> logger) : ISanctionService
{
    /// <inheritdoc />
    public async Task<SanctionResponse> ImposeAsync(
        Guid arbiterId,
        Guid incidentId,
        string subjectRole,
        int step,
        string justification,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var role = RepositoryExtensions.Parse<PartyRole>(subjectRole, "Party role '{0}' is unknown.");
        var incident = await incidents.GetForReadingAsync(incidentId, cancellationToken);
        var subject = incident.Subject.Role == role
            ? incident.Subject
            : incident.Complainant is { } complainant && complainant.Role == role
                ? complainant
                : throw new SanctionNotAllowedException("Only a party of the incident can be sanctioned.");

        var hasSanction = await sanctions
            .OfSubject(subject)
            .AnyAsync(sanction => sanction.IncidentId == incidentId && sanction.LiftedAt == null, cancellationToken);

        if (hasSanction)
        {
            throw new ConflictException(string.Format(
                CultureInfo.InvariantCulture,
                "Incident '{0}' already has a sanction of this party.",
                incidentId));
        }

        // The ladder continues from the latest sanction that was not lifted.
        var latestStep = await sanctions
            .OfSubject(subject)
            .Where(sanction => sanction.LiftedAt == null)
            .OrderByDescending(sanction => sanction.ImposedAt)
            .Select(sanction => sanction.Step)
            .FirstOrDefaultAsync(cancellationToken);

        var sanction = Sanction.Create(
            incident,
            subject,
            SanctionStep.Of(step),
            latestStep,
            arbiterId,
            Justification.Of(justification),
            now);

        await sanctions.CreateAsync(sanction, cancellationToken);

        logger.LogInformation(
            "Sanction {SanctionId} of step {Step} imposed on {Role} {UserId}",
            sanction.Id,
            sanction.Step.Value,
            subject.Role,
            subject.UserId);

        return sanction.ToResponse(now);
    }

    /// <inheritdoc />
    public async Task<SanctionResponse> LiftAsync(
        Guid reviewerId,
        bool asAdministrator,
        Guid sanctionId,
        string justification,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var sanction = await sanctions.GetTrackedAsync(sanctionId, cancellationToken);
        var actor = Actor.Of(asAdministrator ? ActorRole.PlatformAdministrator : ActorRole.PlatformSupport, reviewerId);

        sanction.Lift(actor, Justification.Of(justification), now);
        await sanctions.UpdateAsync(sanction, cancellationToken);

        logger.LogInformation("Sanction {SanctionId} lifted", sanctionId);

        return sanction.ToResponse(now);
    }

    /// <inheritdoc />
    public Task<PagedResponse<SanctionResponse>> GetOwnPageAsync(
        Guid userId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        return sanctions
            .AsQueryable()
            .AsNoTracking()
            .Where(sanction => sanction.Subject.UserId == userId)
            .OrderByDescending(sanction => sanction.ImposedAt)
            .ThenByDescending(sanction => sanction.Id)
            .ToPageAsync(pageNumber, pageSize, sanction => sanction.ToResponse(now), cancellationToken);
    }

    /// <inheritdoc />
    public Task<PagedResponse<SanctionResponse>> GetPageAsync(
        Guid? subjectId,
        bool? isActive,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var query = sanctions.AsQueryable().AsNoTracking();

        if (subjectId is { } chosenSubject)
        {
            query = query.Where(sanction => sanction.Subject.UserId == chosenSubject);
        }

        if (isActive is { } active)
        {
            query = active
                ? query.Where(sanction => sanction.LiftedAt == null
                    && sanction.ImposedAt <= now
                    && (sanction.ExpiresAt == null || sanction.ExpiresAt > now))
                : query.Where(sanction => sanction.LiftedAt != null
                    || sanction.ImposedAt > now
                    || (sanction.ExpiresAt != null && sanction.ExpiresAt <= now));
        }

        return query
            .OrderByDescending(sanction => sanction.ImposedAt)
            .ThenByDescending(sanction => sanction.Id)
            .ToPageAsync(pageNumber, pageSize, sanction => sanction.ToResponse(now), cancellationToken);
    }
}