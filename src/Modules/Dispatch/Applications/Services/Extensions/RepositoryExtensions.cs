using System.Globalization;
using Microsoft.EntityFrameworkCore;
using NoMoreTears.Modules.Dispatch.Domain.Aggregates;
using NoMoreTears.Modules.Dispatch.Domain.Enums;
using NoMoreTears.Shared.Common.Exceptions.Client;
using NoMoreTears.Shared.Postgres.Abstractions.Repositories;

namespace NoMoreTears.Modules.Dispatch.Applications.Services.Extensions;

/// <summary>
///     Loading of Dispatch aggregates with a not found check.
/// </summary>
internal static class RepositoryExtensions
{
    /// <summary>
    ///     Mapped backing field of <see cref="Master.CategoryIds"/>.
    /// </summary>
    private const string CategoryIdsProperty = "_categoryIds";

    /// <summary>
    ///     Loads the tracked open distribution of a request.
    /// </summary>
    public static Task<Distribution?> FindOpenTrackedAsync(
        this IRepository<Distribution, Guid> distributions,
        Guid requestId,
        CancellationToken cancellationToken)
    {
        return distributions
            .AsQueryable()
            .FirstOrDefaultAsync(
                distribution => distribution.RequestId == requestId && distribution.Status == DistributionStatus.Open,
                cancellationToken);
    }

    /// <summary>
    ///     Loads the latest distribution of a request for reading.
    /// </summary>
    public static Task<Distribution?> FindLatestForReadingAsync(
        this IRepository<Distribution, Guid> distributions,
        Guid requestId,
        CancellationToken cancellationToken)
    {
        return distributions
            .AsQueryable()
            .AsNoTracking()
            .Where(distribution => distribution.RequestId == requestId)
            .OrderByDescending(distribution => distribution.CreatedAt)
            .ThenByDescending(distribution => distribution.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <summary>
    ///     Loads a distribution for reading.
    /// </summary>
    public static async Task<Distribution> GetForReadingAsync(
        this IRepository<Distribution, Guid> distributions,
        Guid distributionId,
        CancellationToken cancellationToken)
    {
        return await distributions
            .AsQueryable()
            .AsNoTracking()
            .FirstOrDefaultAsync(distribution => distribution.Id == distributionId, cancellationToken)
            ?? throw NotFound("Distribution '{0}' was not found.", distributionId);
    }

    /// <summary>
    ///     Loads a tracked master.
    /// </summary>
    public static Task<Master?> FindTrackedAsync(
        this IRepository<Master, Guid> masters,
        Guid masterId,
        CancellationToken cancellationToken)
    {
        return masters
            .AsQueryable()
            .FirstOrDefaultAsync(master => master.Id == masterId, cancellationToken);
    }

    /// <summary>
    ///     Loads a master for reading.
    /// </summary>
    public static Task<Master?> FindForReadingAsync(
        this IRepository<Master, Guid> masters,
        Guid masterId,
        CancellationToken cancellationToken)
    {
        return masters
            .AsQueryable()
            .AsNoTracking()
            .FirstOrDefaultAsync(master => master.Id == masterId, cancellationToken);
    }

    /// <summary>
    ///     Loads, for reading, the masters with the category and a zone and a schedule; whether the zone covers
    ///     the address is checked by the domain. Availability, schedule and load are checked when the request
    ///     is announced or shown, not here.
    /// </summary>
    public static Task<List<Master>> GetPossibleCandidatesAsync(
        this IRepository<Master, Guid> masters,
        Guid categoryId,
        CancellationToken cancellationToken)
    {
        // "All of [category] in CategoryIds" is translated by Npgsql to "@categories <@ CategoryIds",
        // which the GIN index IX_Masters_CategoryIds serves (a plain Contains becomes "= ANY", which it cannot).
        Guid[] categories = [categoryId];

        return masters
            .AsQueryable()
            .AsNoTracking()
            .Where(master => categories.All(category => EF.Property<List<Guid>>(master, CategoryIdsProperty).Contains(category))
                && master.ServiceArea != null
                && master.WorkSchedule != null)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    ///     Returns whether a master took on the request at or after the given moment, so the publication
    ///     is already accepted (events of Requests may arrive out of order). Both lookups use the indexes on
    ///     <c>RequestId</c> of the assignment tables.
    /// </summary>
    public static async Task<bool> IsAcceptedSinceAsync(
        this IRepository<Master, Guid> masters,
        Guid requestId,
        DateTimeOffset since,
        CancellationToken cancellationToken)
    {
        var isActive = await masters
            .AsQueryable()
            .AsNoTracking()
            .SelectMany(master => master.ActiveAssignments)
            .AnyAsync(assignment => assignment.RequestId == requestId && assignment.AcceptedAt >= since, cancellationToken);

        return isActive || await masters
            .AsQueryable()
            .AsNoTracking()
            .SelectMany(master => master.FinishedAssignments)
            .AnyAsync(assignment => assignment.RequestId == requestId && assignment.AcceptedAt >= since, cancellationToken);
    }

    /// <summary>
    ///     Loads the version of the dispatch parameters in effect at the given moment.
    ///     The default version is seeded by the migrations.
    /// </summary>
    public static async Task<DispatchPolicy> GetEffectiveAsync(
        this IRepository<DispatchPolicy, Guid> policies,
        DateTimeOffset moment,
        CancellationToken cancellationToken)
    {
        return await policies
            .AsQueryable()
            .AsNoTracking()
            .Where(policy => policy.EffectiveFrom <= moment)
            .OrderByDescending(policy => policy.EffectiveFrom)
            .ThenByDescending(policy => policy.Id)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new InvalidOperationException("No dispatch policy is in effect; apply the Dispatch migrations.");
    }

    /// <summary>
    ///     Loads a version of the dispatch parameters for reading.
    /// </summary>
    public static async Task<DispatchPolicy> GetForReadingAsync(
        this IRepository<DispatchPolicy, Guid> policies,
        Guid policyId,
        CancellationToken cancellationToken)
    {
        return await policies
            .AsQueryable()
            .AsNoTracking()
            .FirstOrDefaultAsync(policy => policy.Id == policyId, cancellationToken)
            ?? throw NotFound("Dispatch policy '{0}' was not found.", policyId);
    }

    /// <summary>
    ///     Loads the versions used by the given distributions.
    /// </summary>
    public static async Task<Dictionary<Guid, DispatchPolicy>> GetUsedByAsync(
        this IRepository<DispatchPolicy, Guid> policies,
        IEnumerable<Distribution> distributions,
        CancellationToken cancellationToken)
    {
        var policyIds = distributions.Select(distribution => distribution.PolicyId).Distinct().ToList();

        return await policies
            .AsQueryable()
            .AsNoTracking()
            .Where(policy => policyIds.Contains(policy.Id))
            .ToDictionaryAsync(policy => policy.Id, cancellationToken);
    }

    /// <summary>
    ///     Parses an optional status filter.
    /// </summary>
    public static DistributionStatus? ParseStatus(string? status)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            return null;
        }

        return Enum.TryParse<DistributionStatus>(status, ignoreCase: true, out var parsed) && Enum.IsDefined(parsed)
            ? parsed
            : throw new BadRequestException($"Distribution status '{status}' is unknown.");
    }

    public static NotFoundException MasterNotFound(Guid masterId) =>
        NotFound("Master '{0}' is unknown to Dispatch.", masterId);

    public static NotFoundException RequestNotInFeed(Guid requestId) =>
        NotFound("Request '{0}' is not in the feed.", requestId);

    private static NotFoundException NotFound(string template, Guid identifier) =>
        new(string.Format(CultureInfo.InvariantCulture, template, identifier));
}