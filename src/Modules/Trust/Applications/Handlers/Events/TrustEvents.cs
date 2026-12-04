using NoMoreTears.Modules.Trust.Applications.Services.Results;
using NoMoreTears.Modules.Trust.Contracts.Events;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Events;

/// <summary>
///     Integration events of Trust built from the responses of the services.
/// </summary>
internal static class TrustEvents
{
    public static Task PublishReputationAsync(
        this IEventPublisher<ITrustOutbox> eventPublisher,
        MasterProfileResponse reputation,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(eventPublisher);
        ArgumentNullException.ThrowIfNull(reputation);

        var calculatedAt = reputation.CalculatedAt
            ?? throw new InvalidOperationException($"Reputation of master {reputation.MasterId} is not calculated.");

        return eventPublisher.PublishAsync(
            new ReputationRecalculatedEvent(reputation.MasterId, reputation.Reputation, reputation.VerifiedReviews, calculatedAt, calculatedAt),
            cancellationToken);
    }

    public static Task PublishOpenedAsync(
        this IEventPublisher<ITrustOutbox> eventPublisher,
        IncidentResponse incident,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(eventPublisher);
        ArgumentNullException.ThrowIfNull(incident);

        return eventPublisher.PublishAsync(
            new IncidentOpenedEvent(
                incident.Id,
                incident.Kind,
                incident.RequestId,
                incident.Subject.UserId,
                incident.Subject.Role,
                incident.OpenedAt,
                incident.OpenedAt),
            cancellationToken);
    }

    public static Task PublishDecidedAsync(
        this IEventPublisher<ITrustOutbox> eventPublisher,
        IncidentResponse incident,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(eventPublisher);
        ArgumentNullException.ThrowIfNull(incident);

        var decision = incident.Decision
            ?? throw new InvalidOperationException($"Incident {incident.Id} has no decision.");

        return eventPublisher.PublishAsync(
            new IncidentDecidedEvent(
                incident.Id,
                incident.Kind,
                incident.RequestId,
                incident.Subject.UserId,
                incident.Subject.Role,
                incident.Complainant?.UserId,
                incident.Complainant?.Role,
                decision.Outcome,
                decision.DecidedAt,
                incident.AppealDeadline ?? decision.DecidedAt,
                decision.DecidedAt),
            cancellationToken);
    }

    public static Task PublishAppealDecidedAsync(
        this IEventPublisher<ITrustOutbox> eventPublisher,
        IncidentResponse incident,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(eventPublisher);
        ArgumentNullException.ThrowIfNull(incident);

        var appeal = incident.Appeal
            ?? throw new InvalidOperationException($"Incident {incident.Id} has no appeal.");
        var decision = incident.AppealDecision
            ?? throw new InvalidOperationException($"The appeal of incident {incident.Id} is not decided.");
        var finalOutcome = incident.FinalOutcome
            ?? throw new InvalidOperationException($"Incident {incident.Id} has no decision.");

        return eventPublisher.PublishAsync(
            new IncidentAppealDecidedEvent(
                incident.Id,
                incident.Kind,
                incident.RequestId,
                incident.Subject.UserId,
                incident.Subject.Role,
                incident.Complainant?.UserId,
                incident.Complainant?.Role,
                appeal.Appellant.UserId,
                appeal.Appellant.Role,
                decision.Outcome,
                finalOutcome,
                decision.DecidedAt,
                decision.DecidedAt),
            cancellationToken);
    }

    public static async Task PublishClosedAsync(
        this IEventPublisher<ITrustOutbox> eventPublisher,
        IncidentResult result,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(eventPublisher);
        ArgumentNullException.ThrowIfNull(result);

        var incident = result.Incident;
        var closedAt = incident.ClosedAt
            ?? throw new InvalidOperationException($"Incident {incident.Id} is not closed.");

        await eventPublisher.PublishAsync(new IncidentClosedEvent(incident.Id, incident.RequestId, closedAt, closedAt), cancellationToken);

        foreach (var sanction in result.LiftedSanctions)
        {
            await eventPublisher.PublishLiftedAsync(sanction, cancellationToken);
        }
    }

    public static Task PublishImposedAsync(
        this IEventPublisher<ITrustOutbox> eventPublisher,
        SanctionResponse sanction,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(eventPublisher);
        ArgumentNullException.ThrowIfNull(sanction);

        return eventPublisher.PublishAsync(
            new SanctionImposedEvent(
                sanction.Id,
                sanction.Subject.UserId,
                sanction.Subject.Role,
                sanction.Kind,
                sanction.Step,
                sanction.IncidentId,
                sanction.ImposedAt,
                sanction.ExpiresAt,
                sanction.ImposedAt),
            cancellationToken);
    }

    public static Task PublishLiftedAsync(
        this IEventPublisher<ITrustOutbox> eventPublisher,
        SanctionResponse sanction,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(eventPublisher);
        ArgumentNullException.ThrowIfNull(sanction);

        var liftedAt = sanction.LiftedAt
            ?? throw new InvalidOperationException($"Sanction {sanction.Id} is not lifted.");

        return eventPublisher.PublishAsync(
            new SanctionLiftedEvent(sanction.Id, sanction.Subject.UserId, sanction.Subject.Role, sanction.Kind, liftedAt, liftedAt),
            cancellationToken);
    }

    public static Task PublishAppliedAsync(
        this IEventPublisher<ITrustOutbox> eventPublisher,
        MeasureResponse measure,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(eventPublisher);
        ArgumentNullException.ThrowIfNull(measure);

        return eventPublisher.PublishAsync(
            new TemporaryMeasureAppliedEvent(
                measure.Id,
                measure.Subject.UserId,
                measure.Subject.Role,
                measure.Rule,
                [.. measure.Effects.Select(effect => effect.Kind)],
                measure.StartsAt,
                measure.ExpiresAt,
                measure.StartsAt),
            cancellationToken);
    }

    public static Task PublishLiftedAsync(
        this IEventPublisher<ITrustOutbox> eventPublisher,
        MeasureResponse measure,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(eventPublisher);
        ArgumentNullException.ThrowIfNull(measure);

        var liftedAt = measure.EndedAt
            ?? throw new InvalidOperationException($"Measure {measure.Id} is not lifted.");

        return eventPublisher.PublishAsync(
            new TemporaryMeasureLiftedEvent(
                measure.Id,
                measure.Subject.UserId,
                measure.Subject.Role,
                measure.Rule,
                [.. measure.Effects.Select(effect => effect.Kind)],
                liftedAt,
                liftedAt),
            cancellationToken);
    }

    public static async Task PublishSignalAsync(
        this IEventPublisher<ITrustOutbox> eventPublisher,
        SignalResult result,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(eventPublisher);
        ArgumentNullException.ThrowIfNull(result);

        foreach (var incident in result.OpenedIncidents)
        {
            await eventPublisher.PublishOpenedAsync(incident, cancellationToken);
        }

        foreach (var measure in result.AppliedMeasures)
        {
            await eventPublisher.PublishAppliedAsync(measure, cancellationToken);
        }
    }

    /// <summary>
    ///     Recalculates the reputation of a master and publishes it, if the change affected one.
    /// </summary>
    public static async Task PublishReputationOfAsync(
        this IEventPublisher<ITrustOutbox> eventPublisher,
        IReputationService reputationService,
        Guid? masterId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(reputationService);

        if (masterId is not { } master)
        {
            return;
        }

        var reputation = await reputationService.RecalculateAsync(master, cancellationToken);
        await eventPublisher.PublishReputationAsync(reputation, cancellationToken);
    }
}