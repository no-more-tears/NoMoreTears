namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.UploadEvidenceFile;

public sealed class UploadEvidenceFileCommandHandler(
    IEvidenceUploadService uploadService) : ICommandHandler<UploadEvidenceFileCommand, EvidenceUploadResponse>
{
    public async Task<EvidenceUploadResponse> Handle(
        UploadEvidenceFileCommand request,
        CancellationToken cancellationToken)
    {
        return await uploadService.UploadAsync(request.UserId, request.Content, request.ContentType, request.SizeInBytes, cancellationToken);
    }
}