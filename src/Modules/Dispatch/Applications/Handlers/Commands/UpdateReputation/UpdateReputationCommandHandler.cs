namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.UpdateReputation;

public sealed class UpdateReputationCommandHandler(
    IMasterService masterService) : ICommandHandler<UpdateReputationCommand>
{
    public async Task Handle(
        UpdateReputationCommand request,
        CancellationToken cancellationToken)
    {
        await masterService.UpdateReputationAsync(request.MasterId, request.Reputation, request.CalculatedAt, cancellationToken);
    }
}