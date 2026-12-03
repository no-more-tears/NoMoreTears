namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.ApplyMeasure;

public sealed class ApplyMeasureCommandHandler(
    IMasterService masterService) : ICommandHandler<ApplyMeasureCommand>
{
    public async Task Handle(
        ApplyMeasureCommand request,
        CancellationToken cancellationToken)
    {
        await masterService.ApplyMeasureAsync(
            request.MasterId,
            request.MeasureId,
            request.Kinds,
            request.StartsAt,
            request.EndsAt,
            cancellationToken);
    }
}