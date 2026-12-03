namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.LiftMeasure;

public sealed class LiftMeasureCommandHandler(
    IMasterService masterService) : ICommandHandler<LiftMeasureCommand>
{
    public async Task Handle(
        LiftMeasureCommand request,
        CancellationToken cancellationToken)
    {
        await masterService.LiftMeasureAsync(request.MasterId, request.MeasureId, request.LiftedAt, cancellationToken);
    }
}