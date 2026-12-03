namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.ContestMeasure;

public sealed class ContestMeasureCommandHandler(
    IMeasureService measureService) : ICommandHandler<ContestMeasureCommand, MeasureResponse>
{
    public async Task<MeasureResponse> Handle(
        ContestMeasureCommand request,
        CancellationToken cancellationToken)
    {
        return await measureService.ContestAsync(request.UserId, request.MeasureId, request.Statement, cancellationToken);
    }
}