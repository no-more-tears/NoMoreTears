namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.LiftMeasure;

public sealed class LiftMeasureCommandHandler(
    IMeasureService measureService,
    IEventPublisher<ITrustOutbox> eventPublisher) : ICommandHandler<LiftMeasureCommand, MeasureResponse>
{
    public async Task<MeasureResponse> Handle(
        LiftMeasureCommand request,
        CancellationToken cancellationToken)
    {
        var response = await measureService.LiftAsync(request.ReviewerId, request.AsAdministrator, request.MeasureId, request.Justification, cancellationToken);

        await eventPublisher.PublishLiftedAsync(response, cancellationToken);

        return response;
    }
}