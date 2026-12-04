namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.ProcessMeasures;

public sealed class ProcessMeasuresCommandHandler(
    IMeasureService measureService,
    IEventPublisher<ITrustOutbox> eventPublisher) : ICommandHandler<ProcessMeasuresCommand, int>
{
    public async Task<int> Handle(
        ProcessMeasuresCommand request,
        CancellationToken cancellationToken)
    {
        var result = await measureService.ProcessDueAsync(request.BatchSize, cancellationToken);

        // An expired measure ends its effects like a lifted one (a feed suspension in Dispatch, a verification hold in Masters).
        foreach (var measure in result.Expired)
        {
            await eventPublisher.PublishLiftedAsync(measure, cancellationToken);
        }

        return result.Processed;
    }
}
