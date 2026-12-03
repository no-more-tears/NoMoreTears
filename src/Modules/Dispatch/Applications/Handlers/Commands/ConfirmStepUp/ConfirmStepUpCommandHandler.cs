namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.ConfirmStepUp;

public sealed class ConfirmStepUpCommandHandler(
    IMasterService masterService,
    IEventPublisher<IDispatchOutbox> eventPublisher) : ICommandHandler<ConfirmStepUpCommand, MasterDispatchResponse>
{
    public async Task<MasterDispatchResponse> Handle(
        ConfirmStepUpCommand request,
        CancellationToken cancellationToken)
    {
        var response = await masterService.ConfirmStepUpAsync(request.MasterId, cancellationToken);
        var confirmedAt = response.LastUpdatedAt ?? response.CreatedAt
            ?? throw new InvalidOperationException($"Master {response.MasterId} has no change time.");

        await eventPublisher.PublishAsync(
            new StepUpConfirmedEvent(response.MasterId, request.ConfirmedBy, confirmedAt, confirmedAt),
            cancellationToken);

        return response;
    }
}