using NoMoreTears.Shared.RabbitMq.Contracts;

namespace NoMoreTears.Modules.Trust.Contracts.Events;

/// <summary>
///     The reputation of a master was recalculated after a relevant event (FR-TRS-02).
///     Dispatch uses it as Rep(m) in the scoring.
/// </summary>
/// <param name="Reputation">Rep(m) from 0 to 1 (Bayesian average divided by 5).</param>
public sealed record ReputationRecalculatedEvent(
    Guid MasterId,
    double Reputation,
    int VerifiedReviews,
    DateTimeOffset CalculatedAt,
    DateTimeOffset OccurredAt) : IntegrationEvent(OccurredAt);