namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.ProcessMeasures;

public sealed class ProcessMeasuresCommandHandler(
    IMeasureService measureService) : ICommandHandler<ProcessMeasuresCommand, int>
{
    public async Task<int> Handle(
        ProcessMeasuresCommand request,
        CancellationToken cancellationToken)
    {
        return await measureService.ProcessDueAsync(request.BatchSize, cancellationToken);
    }
}