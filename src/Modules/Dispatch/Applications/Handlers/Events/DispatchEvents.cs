namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Events;

/// <summary>
///     Builds and publishes integration events of the Dispatch module from the state returned by services.
/// </summary>
internal static class DispatchEvents
{
    /// <summary>
    ///     Publishes <see cref="RequestOfferedEvent"/> for the masters of the current wave, when there are any.
    /// </summary>
    public static async Task PublishOfferedAsync(
        this IEventPublisher<IDispatchOutbox> eventPublisher,
        DistributionResponse? distribution,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(eventPublisher);

        if (distribution is null)
        {
            return;
        }

        var masterIds = distribution.Candidates
            .Where(candidate => candidate.Wave == distribution.CurrentWave)
            .Select(candidate => candidate.MasterId)
            .ToList();

        if (masterIds.Count == 0)
        {
            return;
        }

        await eventPublisher.PublishAsync(
            new RequestOfferedEvent(
                distribution.Id,
                distribution.RequestId,
                distribution.CategoryId,
                distribution.CurrentWave,
                masterIds,
                distribution.AcceptanceDeadline,
                distribution.WaveOpenedAt,
                distribution.WaveOpenedAt),
            cancellationToken);
    }
}