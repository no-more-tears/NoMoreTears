using Microsoft.EntityFrameworkCore;
using NoMoreTears.Modules.Dispatch.Applications.Services.Abstractions;
using NoMoreTears.Modules.Dispatch.Applications.Services.Extensions;
using NoMoreTears.Modules.Dispatch.Applications.Services.Mappings;
using NoMoreTears.Modules.Dispatch.Contracts.Responses;
using NoMoreTears.Modules.Dispatch.Domain.Aggregates;
using NoMoreTears.Modules.Dispatch.Domain.Enums;
using NoMoreTears.Shared.Postgres.Abstractions.Repositories;

namespace NoMoreTears.Modules.Dispatch.Applications.Services;

/// <summary>
///     Feed of a master: open distributions in which the request is offered to the master, ordered by score.
///     The master sees only the own score and its factors, not the data of other candidates (FR-DSP-08).
/// </summary>
public sealed class FeedService(
    IRepository<Distribution, Guid> distributions,
    IRepository<Master, Guid> masters,
    IRepository<DispatchPolicy, Guid> policies,
    TimeProvider timeProvider) : IFeedService
{
    /// <inheritdoc />
    public async Task<FeedResponse> GetFeedAsync(
        Guid masterId,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var policy = await policies.GetEffectiveAsync(now, cancellationToken);
        var master = await masters.FindForReadingAsync(masterId, cancellationToken);

        if (master is null)
        {
            return new FeedResponse(ResponseMappings.UnknownMasterStatus(policy), [], ResponseMappings.FeedRefreshSeconds);
        }

        var status = master.ToStatus(policy, now);

        if (!status.IsReceivingRequests || !status.CanTakeOn)
        {
            return new FeedResponse(status, [], ResponseMappings.FeedRefreshSeconds);
        }

        var offered = await OfferedQuery(masterId, now).ToListAsync(cancellationToken);

        // Distributions are planned from the category and the zone only; availability, schedule, suspension and
        // load are checked now, and Masters may also have changed the categories or the zone since planning.
        var visible = offered
            .Where(distribution => master.CanBeOfferedAt(distribution.CategoryId, distribution.Location, policy, now))
            .ToList();
        var used = await policies.GetUsedByAsync(visible, cancellationToken);

        var items = visible
            .Select(distribution => distribution.ToFeedItem(masterId, used[distribution.PolicyId]))
            .OrderByDescending(item => item.Score.Total)
            .ThenBy(item => item.AcceptanceDeadline)
            .ToList();

        return new FeedResponse(status, items, ResponseMappings.FeedRefreshSeconds);
    }

    /// <inheritdoc />
    public async Task<FeedItemResponse> GetItemAsync(
        Guid masterId,
        Guid requestId,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var master = await masters.FindForReadingAsync(masterId, cancellationToken)
            ?? throw RepositoryExtensions.RequestNotInFeed(requestId);
        var effectivePolicy = await policies.GetEffectiveAsync(now, cancellationToken);

        // The same checks as the feed: the request is shown only while the master can take it.
        var distribution = await OfferedQuery(masterId, now)
            .FirstOrDefaultAsync(found => found.RequestId == requestId, cancellationToken);

        if (distribution is null
            || !master.CanBeOfferedAt(distribution.CategoryId, distribution.Location, effectivePolicy, now))
        {
            throw RepositoryExtensions.RequestNotInFeed(requestId);
        }

        var policy = await policies.GetForReadingAsync(distribution.PolicyId, cancellationToken);

        return distribution.ToFeedItem(masterId, policy);
    }

    private IQueryable<Distribution> OfferedQuery(
        Guid masterId,
        DateTimeOffset now)
    {
        return distributions
            .AsQueryable()
            .AsNoTracking()
            .Where(distribution => distribution.Status == DistributionStatus.Open
                && distribution.AcceptanceDeadline > now
                && distribution.Candidates.Any(candidate => candidate.MasterId == masterId && candidate.OfferedAt != null));
    }
}