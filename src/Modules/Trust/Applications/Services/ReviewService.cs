using System.Globalization;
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
using NoMoreTears.Shared.Common.Exceptions.Client;
using NoMoreTears.Shared.Common.Pagination;
using NoMoreTears.Shared.Postgres.Abstractions.Repositories;

namespace NoMoreTears.Modules.Trust.Applications.Services;

/// <inheritdoc />
public sealed class ReviewService(
    IRepository<Review, Guid> reviews,
    IRepository<RequestRecord, Guid> records,
    IRepository<Incident, Guid> incidents,
    TimeProvider timeProvider,
    ILogger<ReviewService> logger) : IReviewService
{
    /// <inheritdoc />
    public async Task<ReviewResponse> LeaveAsync(
        Guid clientId,
        Guid requestId,
        int rating,
        string? comment,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var record = await records.FindLatestAsync(requestId, cancellationToken)
            ?? throw RepositoryExtensions.RequestNotFound(requestId);

        if (await reviews.ExistsAsync(review => review.RequestId == requestId, cancellationToken))
        {
            throw new ConflictException(string.Format(
                CultureInfo.InvariantCulture,
                "A review of request '{0}' has already been left.",
                requestId));
        }

        var review = Review.Create(
            record.ToSnapshot(),
            clientId,
            Rating.Of(rating),
            string.IsNullOrWhiteSpace(comment) ? null : ReviewComment.Of(comment),
            now);

        // FR-TRS-04: a review of a disputed request does not influence the reputation until the incident is closed.
        // An incident about another master of a republished request does not dispute this review.
        if (await incidents.FindOpenForRequestAsync(requestId, cancellationToken) is { } openIncident
            && openIncident.Involves(Party.Of(PartyRole.Master, review.MasterId)))
        {
            review.Freeze(openIncident.Id, now);
        }

        await LowerRepeatedPairAsync(review, now, cancellationToken);
        await reviews.CreateAsync(review, cancellationToken);

        logger.LogInformation("Review {ReviewId} of request {RequestId} left", review.Id, requestId);

        return review.ToResponse();
    }

    /// <inheritdoc />
    public Task<PagedResponse<ReviewResponse>> GetOwnPageAsync(
        Guid clientId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        return reviews
            .AsQueryable()
            .AsNoTracking()
            .Where(review => review.ClientId == clientId)
            .OrderByDescending(review => review.CreatedAt)
            .ThenByDescending(review => review.Id)
            .ToPageAsync(pageNumber, pageSize, review => review.ToResponse(), cancellationToken);
    }

    /// <inheritdoc />
    public Task<PagedResponse<PublicReviewResponse>> GetMasterPageAsync(
        Guid masterId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        return reviews
            .AsQueryable()
            .AsNoTracking()
            .Where(review => review.MasterId == masterId && review.Status == ReviewStatus.Active)
            .OrderByDescending(review => review.CreatedAt)
            .ThenByDescending(review => review.Id)
            .ToPageAsync(pageNumber, pageSize, review => review.ToPublicResponse(), cancellationToken);
    }

    // Section 4.1: 3 or more 5-star requests of one client–master pair within 30 days lose weight.
    private async Task LowerRepeatedPairAsync(
        Review review,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        if (!review.Rating.IsHighest)
        {
            return;
        }

        var since = now - SignalRules.RepeatedPairPeriod;
        var pairReviews = await reviews
            .AsQueryable()
            .Where(previous => previous.ClientId == review.ClientId
                && previous.MasterId == review.MasterId
                && previous.Rating.Value == TrustRules.MaxRating
                && previous.CreatedAt >= since)
            .ToListAsync(cancellationToken);

        if (!SignalRules.IsRepeatedPair(pairReviews.Count + 1))
        {
            return;
        }

        review.MarkAsRepeatedPair(now);

        var lowered = pairReviews.Where(previous => previous.Weight > TrustRules.RepeatedPairReviewWeight).ToArray();

        foreach (var previous in lowered)
        {
            previous.MarkAsRepeatedPair(now);
        }

        if (lowered.Length > 0)
        {
            await reviews.UpdateManyAsync(lowered, cancellationToken);
        }

        logger.LogInformation(
            "Client {ClientId} and master {MasterId} are a repeated pair, reviews lose weight",
            review.ClientId,
            review.MasterId);
    }
}