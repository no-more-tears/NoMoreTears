namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.SaveFeedAccess;

public sealed class SaveFeedAccessCommandHandler(
    IMasterService masterService) : ICommandHandler<SaveFeedAccessCommand>
{
    public async Task Handle(
        SaveFeedAccessCommand request,
        CancellationToken cancellationToken)
    {
        await masterService.SaveAccessAsync(
            request.MasterId,
            request.CategoryIds,
            request.ServiceArea,
            request.WorkSchedule,
            request.IsAvailable,
            request.SuspendedUntil,
            request.ChangedAt,
            cancellationToken);
    }
}