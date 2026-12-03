using NoMoreTears.Shared.RabbitMq.Contracts;

namespace NoMoreTears.Modules.Trust.Contracts.Events;

/// <summary>
///     An arbiter decided an incident (FR-TRS-05). <see cref="Outcome"/> is <c>ViolationConfirmed</c> or <c>ViolationNotConfirmed</c>;
///     the parties can appeal until <see cref="AppealDeadline"/>.
/// </summary>
public sealed record IncidentDecidedEvent(
    Guid IncidentId,
    string Kind,
    Guid? RequestId,
    Guid SubjectId,
    string SubjectRole,
    Guid? ComplainantId,
    string? ComplainantRole,
    string Outcome,
    DateTimeOffset DecidedAt,
    DateTimeOffset AppealDeadline,
    DateTimeOffset OccurredAt) : IntegrationEvent(OccurredAt);