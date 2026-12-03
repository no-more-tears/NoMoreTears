namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.PlanDistribution;

public sealed class PlanDistributionCommandHandler(
    IDistributionService distributionService,
    IEventPublisher<IDispatchOutbox> eventPublisher) : ICommandHandler<PlanDistributionCommand>
{
    public async Task Handle(
        PlanDistributionCommand request,
        CancellationToken cancellationToken)
    {
        var response = await distributionService.PlanAsync(
            request.RequestId,
            request.PublicationNumber,
            request.CategoryId,
            request.Latitude,
            request.Longitude,
            request.PublishedAt,
            request.AcceptanceDeadline,
            cancellationToken);

        await eventPublisher.PublishOfferedAsync(response, cancellationToken);
    }
}