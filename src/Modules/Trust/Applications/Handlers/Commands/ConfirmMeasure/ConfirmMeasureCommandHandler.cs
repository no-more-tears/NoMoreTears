namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.ConfirmMeasure;

public sealed class ConfirmMeasureCommandHandler(
    IMeasureService measureService) : ICommandHandler<ConfirmMeasureCommand, MeasureResponse>
{
    public async Task<MeasureResponse> Handle(
        ConfirmMeasureCommand request,
        CancellationToken cancellationToken)
    {
        return await measureService.ConfirmAsync(request.ReviewerId, request.AsAdministrator, request.MeasureId, request.Justification, cancellationToken);
    }
}