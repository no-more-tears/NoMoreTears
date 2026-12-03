using NoMoreTears.Modules.Trust.Contracts.Responses;
using NoMoreTears.Modules.Trust.Domain.Aggregates;
using NoMoreTears.Modules.Trust.Domain.Entities;
using NoMoreTears.Modules.Trust.Domain.ValueObjects;

namespace NoMoreTears.Modules.Trust.Applications.Services.Mappings;

internal static class ResponseMappings
{
    public static PartyResponse ToResponse(this Party party) =>
        new(party.Role.ToString(), party.UserId);

    public static ActorResponse ToResponse(this Actor actor) =>
        new(actor.Role.ToString(), actor.UserId);

    public static IReadOnlyList<AuditEntryResponse> ToResponse(this IEnumerable<AuditEntry> trail) =>
    [
        .. trail
            .OrderBy(entry => entry.OccurredAt)
            .ThenBy(entry => entry.Id)
            .Select(entry => new AuditEntryResponse(entry.Id, entry.Action.ToString(), entry.Actor.ToResponse(), entry.Details, entry.OccurredAt))
    ];

    public static ReviewResponse ToResponse(this Review review) =>
        new(
            review.Id,
            review.RequestId,
            review.ClientId,
            review.MasterId,
            review.Rating.Value,
            review.Comment?.Value,
            review.Status.ToString(),
            review.Weight,
            review.CountsTowardReputation,
            review.CreatedAt);

    public static PublicReviewResponse ToPublicResponse(this Review review) =>
        new(review.Id, review.Rating.Value, review.Comment?.Value, review.CreatedAt);

    public static MasterProfileResponse ToResponse(this Reputation reputation) =>
        new(
            reputation.Id,
            reputation.Score,
            reputation.ReviewCount,
            reputation.AverageRating,
            reputation.CompletionRate,
            reputation.NoShowRate,
            reputation.CompletedRequests,
            reputation.CreatedAt,
            reputation.CalculatedAt);

    public static EvidenceUploadResponse ToResponse(this EvidenceUpload upload) =>
        new(upload.Id, upload.File.ContentType, upload.File.SizeInBytes, upload.IncidentId, upload.CreatedAt);

    public static IncidentSummaryResponse ToSummaryResponse(this Incident incident, DateTimeOffset now) =>
        new(
            incident.Id,
            incident.Kind.ToString(),
            incident.RequestId,
            incident.Subject.ToResponse(),
            incident.Complainant?.ToResponse(),
            incident.Priority.ToString(),
            incident.Status.ToString(),
            incident.OpenedAt,
            incident.DecisionDue,
            incident.IsFirstReactionOverdueAt(now),
            incident.IsDecisionOverdueAt(now),
            incident.FinalOutcome?.ToString());

    /// <summary>
    ///     Maps an incident. A participant sees only own evidence: <paramref name="evidenceOf"/> limits it to the user.
    /// </summary>
    public static IncidentResponse ToResponse(this Incident incident, DateTimeOffset now, Guid? evidenceOf = null) =>
        new(
            incident.Id,
            incident.Kind.ToString(),
            incident.RequestId,
            incident.Subject.ToResponse(),
            incident.Complainant?.ToResponse(),
            incident.Priority.ToString(),
            incident.Summary.Value,
            incident.Status.ToString(),
            incident.OpenedAt,
            incident.EvidenceDeadline,
            incident.FirstReactionDue,
            incident.DecisionDue,
            incident.IsFirstReactionOverdueAt(now),
            incident.IsDecisionOverdueAt(now),
            incident.ArbiterId,
            incident.TakenIntoReviewAt,
            incident.Decision is { } decision
                ? new DecisionResponse(decision.ArbiterId, decision.Outcome.ToString(), decision.Justification.Value, decision.DecidedAt)
                : null,
            incident.AppealDeadline,
            incident.Appeal is { } appeal
                ? new AppealResponse(appeal.Appellant.ToResponse(), appeal.Statement.Value, appeal.SubmittedAt)
                : null,
            incident.AppealDecision is { } appealDecision
                ? new AppealDecisionResponse(
                    appealDecision.AdministratorId,
                    appealDecision.Outcome.ToString(),
                    appealDecision.Justification.Value,
                    appealDecision.DecidedAt)
                : null,
            incident.FinalOutcome?.ToString(),
            incident.ClosedAt,
            [
                .. incident.Evidence
                    .Where(evidence => evidenceOf is null || evidence.SubmittedBy.UserId == evidenceOf)
                    .OrderBy(evidence => evidence.SubmittedAt)
                    .Select(ToResponse)
            ],
            incident.AuditTrail.ToResponse());

    public static SanctionResponse ToResponse(this Sanction sanction, DateTimeOffset now) =>
        new(
            sanction.Id,
            sanction.IncidentId,
            sanction.Subject.ToResponse(),
            sanction.Step.Value,
            sanction.LadderStep.Value,
            sanction.IsStepSkipped,
            sanction.Kind.ToString(),
            sanction.Justification.Value,
            sanction.ArbiterId,
            sanction.ImposedAt,
            sanction.ExpiresAt,
            sanction.LiftedAt,
            sanction.IsActiveAt(now),
            sanction.AuditTrail.ToResponse());

    public static MeasureResponse ToResponse(this TemporaryMeasure measure, DateTimeOffset now) =>
        new(
            measure.Id,
            measure.Rule.ToString(),
            measure.ReasonCode,
            measure.Subject.ToResponse(),
            measure.RequestId,
            measure.IncidentId,
            measure.Explanation.Value,
            [.. measure.Effects.Select(effect => new MeasureEffectResponse(effect.Kind.ToString(), effect.Duration))],
            measure.StartsAt,
            measure.ExpiresAt,
            measure.ReviewDue,
            measure.IsReviewOverdueAt(now),
            measure.Status.ToString(),
            measure.IsActiveAt(now),
            measure.Contest is { } contest ? new ContestResponse(contest.Statement.Value, contest.SubmittedAt) : null,
            measure.Reviewer?.ToResponse(),
            measure.ReviewJustification?.Value,
            measure.EndedAt,
            measure.AuditTrail.ToResponse());

    private static EvidenceResponse ToResponse(Evidence evidence) =>
        new(
            evidence.Id,
            evidence.SubmittedBy.ToResponse(),
            evidence.Statement.Value,
            [.. evidence.Files.Select((file, index) => new EvidenceFileResponse(index, file.ContentType, file.SizeInBytes))],
            evidence.SubmittedAt);
}