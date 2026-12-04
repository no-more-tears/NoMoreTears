namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.DeleteExpiredUploads;

public sealed class DeleteExpiredUploadsCommandHandler(
    IEvidenceUploadService uploadService) : ICommandHandler<DeleteExpiredUploadsCommand, int>
{
    public async Task<int> Handle(
        DeleteExpiredUploadsCommand request,
        CancellationToken cancellationToken)
    {
        return await uploadService.DeleteExpiredAsync(request.BatchSize, cancellationToken);
    }
}
