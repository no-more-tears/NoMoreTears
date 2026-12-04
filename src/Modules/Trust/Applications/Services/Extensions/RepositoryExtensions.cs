using System.Globalization;
using Microsoft.EntityFrameworkCore;
using NoMoreTears.Modules.Trust.Domain.Aggregates;
using NoMoreTears.Modules.Trust.Domain.Enums;
using NoMoreTears.Modules.Trust.Domain.ValueObjects;
using NoMoreTears.Shared.Common.Exceptions.Client;
using NoMoreTears.Shared.Common.Pagination;
using NoMoreTears.Shared.Postgres.Abstractions.Repositories;

namespace NoMoreTears.Modules.Trust.Applications.Services.Extensions;

internal static class RepositoryExtensions
{
    public static Task<RequestRecord?> FindLatestAsync(
        this IRepository<RequestRecord, Guid> records,
        Guid requestId,
        CancellationToken cancellationToken)
    {
        return records
            .AsQueryable()
            .Where(record => record.RequestId == requestId)
            .OrderByDescending(record => record.AcceptedAt)
            .ThenByDescending(record => record.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    // The latest acceptance of the request in which the two users are the client and the master, in either order.
    public static Task<RequestRecord?> FindLatestOfPairAsync(
        this IRepository<RequestRecord, Guid> records,
        Guid requestId,
        Guid userId,
        Guid counterpartyId,
        CancellationToken cancellationToken)
    {
        return records
            .AsQueryable()
            .Where(record => record.RequestId == requestId
                && ((record.ClientId == userId && record.MasterId == counterpartyId)
                    || (record.MasterId == userId && record.ClientId == counterpartyId)))
            .OrderByDescending(record => record.AcceptedAt)
            .ThenByDescending(record => record.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public static Task<RequestRecord?> FindOpenAsync(
        this IRepository<RequestRecord, Guid> records,
        Guid requestId,
        Guid masterId,
        CancellationToken cancellationToken)
    {
        return records
            .AsQueryable()
            .Where(record => record.RequestId == requestId && record.MasterId == masterId && record.Outcome == null)
            .OrderByDescending(record => record.AcceptedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public static Task<int> CountOutcomesAsync(
        this IRepository<RequestRecord, Guid> records,
        RequestOutcome outcome,
        Guid? masterId,
        Guid? clientId,
        DateTimeOffset since,
        CancellationToken cancellationToken)
    {
        var query = records.AsQueryable().Where(record => record.Outcome == outcome && record.FinishedAt >= since);

        if (masterId is { } master)
        {
            query = query.Where(record => record.MasterId == master);
        }

        if (clientId is { } client)
        {
            query = query.Where(record => record.ClientId == client);
        }

        return query.CountAsync(cancellationToken);
    }

    public static async Task<Incident> GetTrackedAsync(
        this IRepository<Incident, Guid> incidents,
        Guid incidentId,
        CancellationToken cancellationToken)
    {
        return await incidents
            .AsQueryable()
            .FirstOrDefaultAsync(incident => incident.Id == incidentId, cancellationToken)
            ?? throw IncidentNotFound(incidentId);
    }

    public static async Task<Incident> GetForReadingAsync(
        this IRepository<Incident, Guid> incidents,
        Guid incidentId,
        CancellationToken cancellationToken)
    {
        return await incidents
            .AsQueryable()
            .AsNoTracking()
            .FirstOrDefaultAsync(incident => incident.Id == incidentId, cancellationToken)
            ?? throw IncidentNotFound(incidentId);
    }

    public static Task<Incident?> FindOpenForRequestAsync(
        this IRepository<Incident, Guid> incidents,
        Guid requestId,
        CancellationToken cancellationToken)
    {
        return incidents
            .AsQueryable()
            .AsNoTracking()
            .FirstOrDefaultAsync(
                incident => incident.RequestId == requestId && incident.Status != IncidentStatus.Closed,
                cancellationToken);
    }

    public static async Task<TemporaryMeasure> GetTrackedAsync(
        this IRepository<TemporaryMeasure, Guid> measures,
        Guid measureId,
        CancellationToken cancellationToken)
    {
        return await measures
            .AsQueryable()
            .FirstOrDefaultAsync(measure => measure.Id == measureId, cancellationToken)
            ?? throw MeasureNotFound(measureId);
    }

    public static Task<bool> HasOpenAsync(
        this IRepository<TemporaryMeasure, Guid> measures,
        AutomaticRule rule,
        Party subject,
        DateTimeOffset moment,
        CancellationToken cancellationToken)
    {
        return measures.AsQueryable().AnyAsync(
            measure => measure.Rule == rule
                && measure.Subject.Role == subject.Role
                && measure.Subject.UserId == subject.UserId
                && (measure.Status == MeasureStatus.PendingReview
                    || measure.Status == MeasureStatus.Escalated
                    || measure.Status == MeasureStatus.Confirmed)
                && (measure.ExpiresAt == null || measure.ExpiresAt > moment),
            cancellationToken);
    }

    public static async Task<Sanction> GetTrackedAsync(
        this IRepository<Sanction, Guid> sanctions,
        Guid sanctionId,
        CancellationToken cancellationToken)
    {
        return await sanctions
            .AsQueryable()
            .FirstOrDefaultAsync(sanction => sanction.Id == sanctionId, cancellationToken)
            ?? throw NotFound("Sanction '{0}' was not found.", sanctionId);
    }

    public static IQueryable<Sanction> OfSubject(
        this IRepository<Sanction, Guid> sanctions,
        Party subject)
    {
        return sanctions
            .AsQueryable()
            .Where(sanction => sanction.Subject.Role == subject.Role && sanction.Subject.UserId == subject.UserId);
    }

    public static async Task<List<EvidenceUpload>> GetAttachableAsync(
        this IRepository<EvidenceUpload, Guid> uploads,
        IReadOnlyCollection<Guid>? fileIds,
        CancellationToken cancellationToken)
    {
        if (fileIds is not { Count: > 0 })
        {
            return [];
        }

        var distinctIds = fileIds.Distinct().ToList();
        var found = await uploads
            .AsQueryable()
            .Where(upload => distinctIds.Contains(upload.Id))
            .ToListAsync(cancellationToken);

        var missing = distinctIds.Except(found.Select(upload => upload.Id)).ToList();

        if (missing.Count > 0)
        {
            throw NotFound("Evidence file '{0}' was not found.", missing[0]);
        }

        // Keep the order chosen by the participant.
        return [.. distinctIds.Select(id => found.First(upload => upload.Id == id))];
    }

    public static async Task<PagedResponse<TResponse>> ToPageAsync<TEntity, TResponse>(
        this IQueryable<TEntity> query,
        int pageNumber,
        int pageSize,
        Func<TEntity, TResponse> map,
        CancellationToken cancellationToken)
    {
        var total = await query.LongCountAsync(cancellationToken);
        var items = await query
            .Skip(PagedResponse<TResponse>.Offset(pageNumber, pageSize))
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResponse<TResponse>([.. items.Select(map)], pageNumber, pageSize, total);
    }

    public static TEnum? ParseFilter<TEnum>(string? value, string template)
        where TEnum : struct, Enum
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return Parse<TEnum>(value, template);
    }

    public static TEnum Parse<TEnum>(string value, string template)
        where TEnum : struct, Enum
    {
        return Enum.TryParse<TEnum>(value, ignoreCase: true, out var parsed) && Enum.IsDefined(parsed)
            ? parsed
            : throw new BadRequestException(string.Format(CultureInfo.InvariantCulture, template, value));
    }

    public static NotFoundException RequestNotFound(Guid requestId) =>
        NotFound("Request '{0}' is unknown to Trust.", requestId);

    public static NotFoundException IncidentNotFound(Guid incidentId) =>
        NotFound("Incident '{0}' was not found.", incidentId);

    public static NotFoundException MeasureNotFound(Guid measureId) =>
        NotFound("Temporary measure '{0}' was not found.", measureId);

    public static NotFoundException NotFound(string template, Guid identifier) =>
        new(string.Format(CultureInfo.InvariantCulture, template, identifier));
}