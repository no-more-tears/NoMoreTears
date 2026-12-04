using NoMoreTears.Modules.Dispatch.Applications.Services.Results;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Events;

/// <summary>
///     Builds and publishes integration events of the Dispatch module from the state returned by services.
/// </summary>
internal static class DispatchEvents
{
    /// <summary>
    ///     Announces an opened wave to the masters of the wave who can take the request now.
    ///     Masters of the wave who cannot take it yet see it in the feed once they can.
    /// </summary>
    public static async Task PublishOfferedAsync(
        this IEventPublisher<IDispatchOutbox> eventPublisher,
        WaveOffer? offer,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(eventPublisher);

        if (offer is null || offer.MasterIds.Count == 0)
        {
            return;
        }

        var distribution = offer.Distribution;

        await eventPublisher.PublishAsync(
            new RequestOfferedEvent(
                distribution.Id,
                distribution.RequestId,
                distribution.CategoryId,
                distribution.CurrentWave,
                [.. offer.MasterIds],
                distribution.AcceptanceDeadline,
                distribution.WaveOpenedAt,
                distribution.WaveOpenedAt),
            cancellationToken);
    }
}
