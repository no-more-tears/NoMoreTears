using NoMoreTears.Shared.RabbitMq.Contracts;

namespace NoMoreTears.Modules.Dispatch.Contracts.Events;

/// <summary>
///     A platform administrator created a new version of the dispatch parameters (audit of changes).
/// </summary>
public sealed record DispatchPolicyCreatedEvent(
    Guid PolicyId,
    Guid CreatedBy,
    DateTimeOffset EffectiveFrom,
    DateTimeOffset OccurredAt) : IntegrationEvent(OccurredAt);