using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NoMoreTears.Modules.Trust.Applications.Services.Abstractions;
using NoMoreTears.Modules.Trust.Applications.Services.Configuration;
using NoMoreTears.Modules.Trust.Applications.Services.Files;
using NoMoreTears.Modules.Trust.Applications.Services.Mappings;
using NoMoreTears.Modules.Trust.Contracts.Responses;
using NoMoreTears.Modules.Trust.Domain;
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
    private const string AdvisoryLockSql = "SELECT pg_advisory_xact_lock({0})";

    // Several instances of the background jobs take the lock, so a batch is processed once.
    private const long UploadCleanupLockKey = 0x5452_5553_5550_4C44;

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

        await EnsureBelowLimitAsync(ownerId, now, cancellationToken);

        // The execution strategy can run the command again after a transient failure: the content is read from the start.
        if (content.CanSeek)
        {
            content.Position = 0;
        }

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

    /// <inheritdoc />
    public async Task<int> DeleteExpiredAsync(
        int batchSize,
        CancellationToken cancellationToken)
    {
        await uploads.ExecuteRawSqlAsync(AdvisoryLockSql, cancellationToken, UploadCleanupLockKey);

        var expiredBefore = timeProvider.GetUtcNow() - TrustRules.UnattachedEvidenceUploadRetention;
        var expired = await uploads
            .AsQueryable()
            .Where(upload => upload.IncidentId == null && upload.CreatedAt < expiredBefore)
            .OrderBy(upload => upload.CreatedAt)
            .Take(batchSize)
            .ToListAsync(cancellationToken);

        if (expired.Count == 0)
        {
            return 0;
        }

        // The rows are deleted first: a concurrent change fails the batch before any file is removed.
        // A repeated run after a failed commit removes the files again, which the storage tolerates.
        await uploads.DeleteManyAsync([.. expired], cancellationToken);

        foreach (var upload in expired)
        {
            await fileStorage.DeleteFileAsync(_storage.EvidenceBucket, upload.File.StorageKey, cancellationToken);
        }

        logger.LogInformation("{Count} unattached evidence files deleted", expired.Count);

        return expired.Count;
    }

    // Files that are never attached would otherwise fill the storage without a bound.
    private async Task EnsureBelowLimitAsync(
        Guid ownerId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var attachableSince = now - TrustRules.EvidenceUploadAttachPeriod;
        var unattached = await uploads
            .AsQueryable()
            .CountAsync(
                upload => upload.OwnerId == ownerId && upload.IncidentId == null && upload.CreatedAt >= attachableSince,
                cancellationToken);

        if (unattached >= TrustRules.MaxUnattachedEvidenceUploads)
        {
            throw new ConflictException(string.Format(
                CultureInfo.InvariantCulture,
                "At most {0} uploaded files can wait to be attached to a complaint or evidence.",
                TrustRules.MaxUnattachedEvidenceUploads));
        }
    }
}
