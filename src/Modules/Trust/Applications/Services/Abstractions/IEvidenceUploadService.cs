using NoMoreTears.Modules.Trust.Contracts.Responses;

namespace NoMoreTears.Modules.Trust.Applications.Services.Abstractions;

/// <summary>
///     Files of complaints and evidence.
/// </summary>
public interface IEvidenceUploadService
{
    /// <summary>
    ///     Checks the content of a file and stores it to be attached to a complaint or evidence.
    /// </summary>
    Task<EvidenceUploadResponse> UploadAsync(
        Guid ownerId,
        Stream content,
        string contentType,
        long sizeInBytes,
        CancellationToken cancellationToken);
}