namespace NoMoreTears.Modules.Requests.Applications.Handlers.Commands.FailStaleUploads;

public sealed class FailStaleUploadsCommandHandler(
    IMediaUploadService mediaUploadService,
    IEventPublisher<IRequestsOutbox> eventPublisher) : ICommandHandler<FailStaleUploadsCommand, int>
{
    public async Task<int> Handle(
        FailStaleUploadsCommand request,
        CancellationToken cancellationToken)
    {
        var rejected = await mediaUploadService.FailStaleAsync(request.MaxAge, request.BatchSize, cancellationToken);

        foreach (var result in rejected)
        {
            var upload = result.Upload;
            var processedAt = upload.ProcessedAt!.Value;

            await eventPublisher.PublishAsync(
                new RequestMediaUploadFailedEvent(result.ClientId, upload.RequestId, upload.Id, upload.FileName, upload.FailureReason ?? string.Empty, processedAt),
                cancellationToken);
            await eventPublisher.PublishObsoleteFilesAsync(upload.RequestId, result.ObsoleteFiles, processedAt, cancellationToken);
        }

        return rejected.Count;
    }
}
