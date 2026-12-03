using NoMoreTears.Shared.RabbitMq.Contracts;

namespace NoMoreTears.Modules.Dispatch.Contracts.Events;

/// <summary>
///     An arbiter confirmed that a master suspected of automation is a human; the master gets requests again.
/// </summary>
public sealed record StepUpConfirmedEvent(
    Guid MasterId,
    Guid ConfirmedBy,
    DateTimeOffset ConfirmedAt,
    DateTimeOffset OccurredAt) : IntegrationEvent(OccurredAt);