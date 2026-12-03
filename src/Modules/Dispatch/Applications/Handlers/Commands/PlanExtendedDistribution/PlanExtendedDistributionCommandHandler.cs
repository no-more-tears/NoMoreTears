namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.PlanExtendedDistribution;

public sealed class PlanExtendedDistributionCommandHandler(
    IDistributionService distributionService,
    IEventPublisher<IDispatchOutbox> eventPublisher) : ICommandHandler<PlanExtendedDistributionCommand>
{
    public async Task Handle(
        PlanExtendedDistributionCommand request,
        CancellationToken cancellationToken)
    {
        var response = await distributionService.PlanExtensionAsync(
            request.RequestId,
            request.ExtendedAt,
            request.AcceptanceDeadline,
            cancellationToken);

        await eventPublisher.PublishOfferedAsync(response, cancellationToken);
    }
}