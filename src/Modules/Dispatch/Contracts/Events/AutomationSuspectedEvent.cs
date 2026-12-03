using NoMoreTears.Shared.RabbitMq.Contracts;

namespace NoMoreTears.Modules.Dispatch.Contracts.Events;

/// <summary>
///     The median reaction time of the latest acceptances of a master is anomalously short (FR-DSP-07).
///     The master gets no requests until an arbiter confirms the step-up verification; Trust records the signal.
/// </summary>
public sealed record AutomationSuspectedEvent(
    Guid MasterId,
    Guid RequestId,
    double MedianReactionTimeInSeconds,
    int SampleSize,
    DateTimeOffset SuspectedAt,
    DateTimeOffset OccurredAt) : IntegrationEvent(OccurredAt);