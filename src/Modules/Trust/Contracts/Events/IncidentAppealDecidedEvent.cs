using NoMoreTears.Shared.RabbitMq.Contracts;

namespace NoMoreTears.Modules.Trust.Contracts.Events;

/// <summary>
///     PlatformAdministrator decided the appeal of an incident decision (FR-TRS-08). The incident is closed afterwards,
///     see <see cref="IncidentClosedEvent"/>.
/// </summary>
/// <param name="Kind">Kind of the incident, see <see cref="Constants.IncidentKinds"/>.</param>
/// <param name="SubjectRole">Role of the subject, see <see cref="Constants.PartyRoles"/>.</param>
/// <param name="Outcome">Outcome of the appeal: <c>DecisionUpheld</c> or <c>DecisionOverturned</c>.</param>
/// <param name="FinalOutcome">Outcome of the incident after the appeal: <c>ViolationConfirmed</c> or <c>ViolationNotConfirmed</c>.</param>
public sealed record IncidentAppealDecidedEvent(
    Guid IncidentId,
    string Kind,
    Guid? RequestId,
    Guid SubjectId,
    string SubjectRole,
    Guid? ComplainantId,
    string? ComplainantRole,
    Guid AppellantId,
    string AppellantRole,
    string Outcome,
    string FinalOutcome,
    DateTimeOffset DecidedAt,
    DateTimeOffset OccurredAt) : IntegrationEvent(OccurredAt);
