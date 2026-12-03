using NoMoreTears.Shared.RabbitMq.Contracts;

namespace NoMoreTears.Modules.Dispatch.Contracts.Events;

/// <summary>
///     A wave of a distribution opened: the request appeared in the feeds of <see cref="MasterIds"/>
///     (FR-DSP-03). Notification tells the masters about new requests in the feed (FR-NTF-02).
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