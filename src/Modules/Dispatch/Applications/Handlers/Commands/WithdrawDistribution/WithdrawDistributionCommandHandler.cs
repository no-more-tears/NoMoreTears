namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.WithdrawDistribution;

public sealed class WithdrawDistributionCommandHandler(
    IDistributionService distributionService) : ICommandHandler<WithdrawDistributionCommand>
{
    public async Task Handle(
        WithdrawDistributionCommand request,
        CancellationToken cancellationToken)
    {
        await distributionService.WithdrawAsync(request.RequestId, cancellationToken);
    }
}