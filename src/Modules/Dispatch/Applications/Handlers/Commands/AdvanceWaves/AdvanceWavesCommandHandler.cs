namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.AdvanceWaves;

public sealed class AdvanceWavesCommandHandler(
    IDistributionService distributionService,
    IEventPublisher<IDispatchOutbox> eventPublisher) : ICommandHandler<AdvanceWavesCommand, int>
{
    public async Task<int> Handle(
        AdvanceWavesCommand request,
        CancellationToken cancellationToken)
    {
        var advanced = await distributionService.AdvanceDueWavesAsync(request.BatchSize, cancellationToken);

        foreach (var distribution in advanced)
        {
            await eventPublisher.PublishOfferedAsync(distribution, cancellationToken);
        }

        return advanced.Count;
    }
}