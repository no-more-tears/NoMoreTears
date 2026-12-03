using System.Globalization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NoMoreTears.Modules.Trust.Applications.Services.Abstractions;
using NoMoreTears.Modules.Trust.Applications.Services.Configuration;
using NoMoreTears.Modules.Trust.Applications.Services.Files;
using NoMoreTears.Modules.Trust.Applications.Services.Mappings;
using NoMoreTears.Modules.Trust.Contracts.Responses;
using NoMoreTears.Modules.Trust.Domain.Aggregates;
using NoMoreTears.Modules.Trust.Domain.ValueObjects;
using NoMoreTears.Shared.Common.Exceptions.Client;
using NoMoreTears.Shared.FileStorage.Abstractions;
using NoMoreTears.Shared.Postgres.Abstractions.Repositories;

namespace NoMoreTears.Modules.Trust.Applications.Services;

/// <inheritdoc />
public sealed class EvidenceUploadService(
    IRepository<EvidenceUpload, Guid> uploads,
    IFileStorage fileStorage,
    IOptions<TrustStorageOptions> storageOptions,
    TimeProvider timeProvider,
    ILogger<EvidenceUploadService> logger) : IEvidenceUploadService
{
    private readonly TrustStorageOptions _storage = storageOptions.Value;

    /// <inheritdoc />
    public async Task<EvidenceUploadResponse> UploadAsync(
        Guid ownerId,
        Stream content,
        string contentType,
        long sizeInBytes,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(content);

        var now = timeProvider.GetUtcNow();
        var id = Guid.CreateVersion7(now);
        var normalizedType = contentType?.Trim() ?? string.Empty;
        var key = string.Create(CultureInfo.InvariantCulture, $"{ownerId:N}/{id:N}{FileSignatures.ExtensionFor(normalizedType)}");

        // The declared type and size are checked before the content is read.
        EvidenceFile.Of(key, normalizedType, sizeInBytes);

        await using var buffer = new MemoryStream();
        await content.CopyToAsync(buffer, cancellationToken);

        var file = EvidenceFile.Of(key, normalizedType, buffer.Length);
        var header = buffer.GetBuffer().AsSpan(0, (int)Math.Min(buffer.Length, FileSignatures.HeaderLength));

        if (!FileSignatures.Matches(header, file.ContentType))
        {
            throw new BadRequestException(string.Format(
                CultureInfo.InvariantCulture,
                "The file content does not match its type '{0}'.",
                file.ContentType));
        }

        buffer.Position = 0;
        await fileStorage.UploadFileAsync(buffer, _storage.EvidenceBucket, key, file.ContentType, cancellationToken);

        var upload = EvidenceUpload.Create(id, ownerId, file, now);
        await uploads.CreateAsync(upload, cancellationToken);

        logger.LogInformation("Evidence file {UploadId} uploaded by {OwnerId}", id, ownerId);

        return upload.ToResponse();
    }
}