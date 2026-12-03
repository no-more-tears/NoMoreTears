namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.LiftSanction;

public sealed class LiftSanctionCommandHandler(
    ISanctionService sanctionService,
    IEventPublisher<ITrustOutbox> eventPublisher) : ICommandHandler<LiftSanctionCommand, SanctionResponse>
{
    public async Task<SanctionResponse> Handle(
        LiftSanctionCommand request,
        CancellationToken cancellationToken)
    {
        var response = await sanctionService.LiftAsync(request.ReviewerId, request.AsAdministrator, request.SanctionId, request.Justification, cancellationToken);

        await eventPublisher.PublishLiftedAsync(response, cancellationToken);

        return response;
    }
}