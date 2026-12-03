using NoMoreTears.Modules.Dispatch.Contracts.Responses;
using NoMoreTears.Modules.Dispatch.Domain;
using NoMoreTears.Modules.Dispatch.Domain.Aggregates;
using NoMoreTears.Modules.Dispatch.Domain.Entities;
using NoMoreTears.Modules.Dispatch.Domain.ValueObjects;

namespace NoMoreTears.Modules.Dispatch.Applications.Services.Mappings;

/// <summary>
///     Manual mapping of Dispatch aggregates to responses.
/// </summary>
internal static class ResponseMappings
{
    /// <summary>
    ///     Maps a distribution with all candidates; <paramref name="policy"/> is the version it was planned with.
    /// </summary>
    public static DistributionResponse ToResponse(
        this Distribution distribution,
        DispatchPolicy policy)
    {
        return new DistributionResponse(
            distribution.Id,
            distribution.RequestId,
            distribution.PublicationNumber,
            distribution.IsRepublication,
            distribution.CategoryId,
            new CoordinatesResponse(distribution.Location.Latitude, distribution.Location.Longitude),
            distribution.PolicyId,
            distribution.Status.ToString(),
            distribution.CurrentWave,
            distribution.WaveOpenedAt,
            distribution.NextWaveAt,
            distribution.AcceptanceDeadline,
            distribution.AcceptedMasterId,
            distribution.AcceptedAt,
            distribution.ExpectedArrivalAt,
            distribution.WithdrawnAt,
            [
                .. distribution.Candidates
                    .OrderBy(candidate => candidate.Wave)
                    .ThenByDescending(candidate => candidate.Score.Total)
                    .Select(candidate => candidate.ToResponse(policy))
            ],
            distribution.CreatedAt,
            distribution.LastUpdatedAt);
    }

    public static DistributionSummaryResponse ToSummary(this Distribution distribution)
    {
        return new DistributionSummaryResponse(
            distribution.Id,
            distribution.RequestId,
            distribution.PublicationNumber,
            distribution.CategoryId,
            distribution.Status.ToString(),
            distribution.CurrentWave,
            distribution.Candidates.Count,
            distribution.AcceptanceDeadline,
            distribution.AcceptedMasterId,
            distribution.CreatedAt,
            distribution.LastUpdatedAt);
    }

    /// <summary>
    ///     Maps the request in the feed of a master with the explanation of its position (FR-DSP-08).
    /// </summary>
    public static FeedItemResponse ToFeedItem(
        this Distribution distribution,
        Guid masterId,
        DispatchPolicy policy)
    {
        var candidate = distribution.Candidates.First(planned => planned.MasterId == masterId);

        return new FeedItemResponse(
            distribution.RequestId,
            distribution.Id,
            distribution.CategoryId,
            distribution.PublicationNumber,
            distribution.IsRepublication,
            candidate.Wave,
            candidate.OfferedAt!.Value,
            distribution.AcceptanceDeadline,
            distribution.ScoreFor(masterId).ToResponse(policy));
    }

    public static ScoreResponse ToResponse(
        this Score score,
        DispatchPolicy policy)
    {
        var weights = policy.Weights;
        var factors = score.Factors;

        return new ScoreResponse(
            score.Total,
            weights.Apply(factors),
            score.IsPenalized ? policy.RestrictionPenalty : 0,
            score.Bonus,
            [
                Factor(nameof(ScoreFactors.Reputation), factors.Reputation, weights.Reputation),
                Factor(nameof(ScoreFactors.Proximity), factors.Proximity, weights.Proximity),
                Factor(nameof(ScoreFactors.Reliability), factors.Reliability, weights.Reliability),
                Factor(nameof(ScoreFactors.Fairness), factors.Fairness, weights.Fairness)
            ]);
    }

    /// <summary>
    ///     Maps whether the master gets requests now; <paramref name="policy"/> is the version in effect.
    /// </summary>
    public static FeedStatusResponse ToStatus(
        this Master master,
        DispatchPolicy policy,
        DateTimeOffset now)
    {
        return new FeedStatusResponse(
            master.IsReceivingRequestsAt(now),
            master.CanTakeOnAt(policy, now),
            master.ActiveAssignments.Count,
            policy.Limits.ActiveRequestsLimit,
            master.CooldownEndAt(now),
            master.NextAcceptanceAllowedAt(policy, now),
            master.IsStepUpRequiredAt(now),
            master.IsExcludedFromWaveOneAt(now),
            master.IsRestrictedAt(now));
    }

    /// <summary>
    ///     Status of a master Dispatch has not heard of yet: Masters has not published the feed access.
    /// </summary>
    public static FeedStatusResponse UnknownMasterStatus(DispatchPolicy policy) =>
        new(false, false, 0, policy.Limits.ActiveRequestsLimit, null, null, false, false, false);

    public static MasterDispatchResponse ToResponse(
        this Master master,
        DispatchPolicy policy,
        DateTimeOffset now)
    {
        var performance = master.PerformanceAt(now);

        return new MasterDispatchResponse(
            master.Id,
            master.ToStatus(policy, now),
            new PerformanceResponse(
                performance.Reputation,
                performance.CompletionRate,
                performance.NoShowRate,
                performance.Reliability,
                performance.CompletedRequests,
                performance.AcceptedLastWeek),
            [.. master.CategoryIds],
            master.IsAvailable,
            master.SuspendedUntil,
            [
                .. master.ActiveAssignments
                    .OrderBy(assignment => assignment.AcceptedAt)
                    .Select(assignment => new ActiveAssignmentResponse(assignment.RequestId, assignment.AcceptedAt))
            ],
            [
                .. master.Measures
                    .OrderByDescending(measure => measure.StartsAt)
                    .Select(measure => measure.ToResponse(now))
            ],
            master.MedianReactionTime()?.TotalSeconds,
            master.AutomationSuspectedAt,
            master.AccessSnapshotAt,
            master.CreatedAt,
            master.LastUpdatedAt);
    }

    public static DispatchPolicyResponse ToResponse(this DispatchPolicy policy)
    {
        return new DispatchPolicyResponse(
            policy.Id,
            new ScoringWeightsResponse(
                policy.Weights.Reputation,
                policy.Weights.Proximity,
                policy.Weights.Reliability,
                policy.Weights.Fairness),
            policy.RepublicationBonus,
            policy.RestrictionPenalty,
            [
                .. policy.Waves.Select(wave => new WaveResponse(
                    wave.Number,
                    wave.TopShare,
                    wave.MinimumCandidates,
                    wave.Window is { } window ? (int)window.TotalMinutes : null,
                    wave.IsFinal))
            ],
            new NewcomerQuotaResponse(policy.NewcomerQuota.Share, policy.NewcomerQuota.CompletedRequestsThreshold),
            new MasterLimitsResponse(
                policy.Limits.ActiveRequestsLimit,
                (int)policy.Limits.CooldownAfterRefusal.TotalMinutes,
                policy.Limits.AcceptanceAttemptsPerMinute,
                (int)policy.Limits.ThrottledAcceptanceInterval.TotalMinutes),
            policy.EffectiveFrom,
            policy.CreatedAt);
    }

    /// <summary>
    ///     Seconds after which a client may refresh the feed (FR-DSP-09).
    /// </summary>
    public static int FeedRefreshSeconds => (int)DispatchRules.FeedRefreshInterval.TotalSeconds;

    private static CandidateResponse ToResponse(
        this Candidate candidate,
        DispatchPolicy policy)
    {
        return new CandidateResponse(
            candidate.MasterId,
            candidate.Wave,
            candidate.IsNewcomer,
            candidate.OfferedAt,
            candidate.Score.ToResponse(policy));
    }

    private static MeasureResponse ToResponse(
        this Measure measure,
        DateTimeOffset now)
    {
        return new MeasureResponse(
            measure.Id,
            measure.Kind.ToString(),
            measure.StartsAt,
            measure.EndsAt,
            measure.LiftedAt,
            measure.IsActiveAt(now));
    }

    private static ScoreFactorResponse Factor(
        string name,
        double value,
        double weight)
    {
        return new ScoreFactorResponse(name, value, weight, value * weight);
    }
}