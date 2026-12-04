using NoMoreTears.Shared.RabbitMq.Contracts;

namespace NoMoreTears.Modules.Dispatch.Contracts.Events;

/// <summary>
///     A wave of a distribution opened (FR-DSP-03): <see cref="MasterIds"/> are the masters of the wave who can
///     take the request at that moment (available, working, not suspended, below the limits). Other masters of
///     the wave see the request in the feed later, when they can take it, without a new event.
///     Notification tells the masters about new requests in the feed (FR-NTF-02).
/// </summary>
public sealed record RequestOfferedEvent(
    Guid DistributionId,
    Guid RequestId,
    Guid CategoryId,
    int Wave,
    IReadOnlyList<Guid> MasterIds,
    DateTimeOffset AcceptanceDeadline,
    DateTimeOffset OfferedAt,
    DateTimeOffset OccurredAt) : IntegrationEvent(OccurredAt);