namespace NoMoreTears.Modules.Masters.Applications.Handlers.Commands.AbandonFileUpload;

public sealed class AbandonFileUploadCommandHandler(
    IFileUploadService fileUploadService,
    IEventPublisher<IMastersOutbox> eventPublisher) : ICommandHandler<AbandonFileUploadCommand>
{
    public async Task Handle(
        AbandonFileUploadCommand request,
        CancellationToken cancellationToken)
    {
        var result = await fileUploadService.AbandonAsync(request.UploadId, cancellationToken);

        if (result is null)
        {
            return;
        }

        var upload = result.Upload;
        var processedAt = upload.ProcessedAt!.Value;

        await eventPublisher.PublishAsync(
            new MasterFileUploadFailedEvent(result.MasterId, upload.Id, upload.Purpose, upload.FileName, upload.FailureReason ?? string.Empty, processedAt),
            cancellationToken);

        await eventPublisher.PublishAsync(new MasterFilesObsoletedEvent(result.MasterId, result.ObsoleteFiles, processedAt), cancellationToken);
    }
}