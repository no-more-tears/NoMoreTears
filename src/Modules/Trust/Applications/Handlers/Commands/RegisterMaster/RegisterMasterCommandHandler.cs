namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.RegisterMaster;

public sealed class RegisterMasterCommandHandler(
    IReputationService reputationService,
    IEventPublisher<ITrustOutbox> eventPublisher) : ICommandHandler<RegisterMasterCommand>
{
    public async Task Handle(
        RegisterMasterCommand request,
        CancellationToken cancellationToken)
    {
        var reputation = await reputationService.RegisterAsync(request.MasterId, request.RegisteredAt, cancellationToken);

        await eventPublisher.PublishReputationAsync(reputation, cancellationToken);
    }
}