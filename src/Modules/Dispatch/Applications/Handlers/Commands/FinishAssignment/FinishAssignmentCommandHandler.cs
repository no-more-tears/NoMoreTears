namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.FinishAssignment;

public sealed class FinishAssignmentCommandHandler(
    IMasterService masterService) : ICommandHandler<FinishAssignmentCommand>
{
    public async Task Handle(
        FinishAssignmentCommand request,
        CancellationToken cancellationToken)
    {
        await masterService.FinishAssignmentAsync(
            request.MasterId,
            request.RequestId,
            request.Outcome,
            request.FinishedAt,
            cancellationToken);
    }
}