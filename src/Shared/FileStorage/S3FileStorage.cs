using Microsoft.Extensions.Logging;
using Minio;
using Minio.DataModel.Args;
using Minio.Exceptions;
using NoMoreTears.Shared.FileStorage.Abstractions;
using NoMoreTears.Shared.FileStorage.Exceptions;
using System.Collections.Concurrent;

namespace NoMoreTears.Shared.FileStorage;

public sealed class S3FileStorage(
    IMinioClient minioClient,
    FileStorageOptions options,
    ILogger<S3FileStorage> logger) : IFileStorage
{
    private const int TempFileBufferSize = 81920;

    private static readonly ConcurrentDictionary<string, byte> KnownBuckets = new();

    public async Task UploadFileAsync(
        Stream payload,
        string bucketName,
        string fileName,
        string contentType,
        CancellationToken cancellationToken)
    {
        if (!payload.CanSeek)
        {
            throw new ArgumentException(
                "Payload stream must be seekable to determine its size.",
                nameof(payload));
        }

        try
        {
            await EnsureBucketExistsAsync(bucketName, cancellationToken);

            var size = payload.Length - payload.Position;

            var putObjectArgs = new PutObjectArgs()
                .WithBucket(bucketName)
                .WithObject(fileName)
                .WithStreamData(payload)
                .WithObjectSize(size)
                .WithContentType(contentType);

            await minioClient.PutObjectAsync(putObjectArgs, cancellationToken);

            logger.LogInformation(
                "File '{FileName}' uploaded to bucket '{BucketName}'",
                fileName, bucketName);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (FileStorageException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new FileStorageException(
                $"Failed to upload file '{fileName}' to bucket '{bucketName}'.", ex);
        }
    }

    public async Task<MemoryStream> DownloadFileAsync(
        string bucketName,
        string fileName,
        CancellationToken cancellationToken)
    {
        var size = await GetSizeAsync(bucketName, fileName, cancellationToken);

        if (size > options.MaxInMemoryDownloadSizeInBytes)
        {
            throw new FileStorageException(
                $"File '{fileName}' in bucket '{bucketName}' has {size} bytes, more than the {options.MaxInMemoryDownloadSizeInBytes} bytes that can be loaded into memory.");
        }

        // One allocation of the exact size instead of repeated doubling of the buffer.
        var memoryStream = new MemoryStream((int)size);
        await DownloadIntoAsync(bucketName, fileName, memoryStream, cancellationToken);

        return memoryStream;
    }

    public async Task<Stream> OpenReadAsync(
        string bucketName,
        string fileName,
        CancellationToken cancellationToken)
    {
        var size = await GetSizeAsync(bucketName, fileName, cancellationToken);

        Stream target = size <= options.InMemoryReadThresholdInBytes
            ? new MemoryStream((int)size)
            : CreateTempFile();

        await DownloadIntoAsync(bucketName, fileName, target, cancellationToken);

        return target;
    }

    public async Task DeleteFileAsync(
        string bucketName,
        string fileName,
        CancellationToken cancellationToken)
    {
        try
        {
            var removeObjectArgs = new RemoveObjectArgs()
                .WithBucket(bucketName)
                .WithObject(fileName);

            await minioClient.RemoveObjectAsync(removeObjectArgs, cancellationToken);

            logger.LogInformation(
                "File '{FileName}' removed from bucket '{BucketName}'",
                fileName, bucketName);
        }
        catch (Exception ex) when (ex is ObjectNotFoundException or BucketNotFoundException)
        {
            // Already removed.
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new FileStorageException(
                $"Failed to remove file '{fileName}' from bucket '{bucketName}'.", ex);
        }
    }

    /// <summary>
    ///     Reads the size of an object, so the download target can be chosen and sized before the body is read.
    /// </summary>
    private async Task<long> GetSizeAsync(
        string bucketName,
        string fileName,
        CancellationToken cancellationToken)
    {
        try
        {
            var statObjectArgs = new StatObjectArgs()
                .WithBucket(bucketName)
                .WithObject(fileName);

            var stat = await minioClient.StatObjectAsync(statObjectArgs, cancellationToken);
            return Math.Max(stat.Size, 0);
        }
        catch (Exception ex) when (ex is not (OperationCanceledException or FileStorageException))
        {
            throw MapDownloadException(ex, bucketName, fileName);
        }
    }

    /// <summary>
    ///     Copies an object into <paramref name="target"/> and rewinds it; the target is disposed when the download fails.
    /// </summary>
    private async Task DownloadIntoAsync(
        string bucketName,
        string fileName,
        Stream target,
        CancellationToken cancellationToken)
    {
        try
        {
            var getObjectArgs = new GetObjectArgs()
                .WithBucket(bucketName)
                .WithObject(fileName)
                .WithCallbackStream(async (stream, ct) =>
                    await stream.CopyToAsync(target, ct));

            await minioClient.GetObjectAsync(getObjectArgs, cancellationToken);
            await target.FlushAsync(cancellationToken);
            target.Position = 0;

            logger.LogInformation(
                "File '{FileName}' downloaded from bucket '{BucketName}'",
                fileName, bucketName);
        }
        catch (Exception ex)
        {
            await target.DisposeAsync();

            if (ex is OperationCanceledException or FileStorageException)
            {
                throw;
            }

            throw MapDownloadException(ex, bucketName, fileName);
        }
    }

    private static FileStorageException MapDownloadException(
        Exception exception,
        string bucketName,
        string fileName) =>
        exception switch
        {
            ObjectNotFoundException or BucketNotFoundException =>
                new FileNotFoundInStorageException(bucketName, fileName, exception),
            _ => new FileStorageException(
                $"Failed to download file '{fileName}' from bucket '{bucketName}'.", exception)
        };

    /// <summary>
    ///     Temporary file that the operating system removes when the stream is closed, also after a crash of the process.
    /// </summary>
    private static FileStream CreateTempFile() =>
        new(
            Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()),
            FileMode.CreateNew,
            FileAccess.ReadWrite,
            FileShare.None,
            TempFileBufferSize,
            FileOptions.DeleteOnClose | FileOptions.Asynchronous);

    private async Task EnsureBucketExistsAsync(
        string bucketName,
        CancellationToken cancellationToken)
    {
        if (KnownBuckets.ContainsKey(bucketName))
        {
            return;
        }

        try
        {
            var existsArgs = new BucketExistsArgs().WithBucket(bucketName);

            if (!await minioClient.BucketExistsAsync(existsArgs, cancellationToken))
            {
                try
                {
                    var makeArgs = new MakeBucketArgs().WithBucket(bucketName);
                    await minioClient.MakeBucketAsync(makeArgs, cancellationToken);

                    logger.LogInformation("Bucket '{BucketName}' created", bucketName);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    var existsNow = await minioClient.BucketExistsAsync(existsArgs, cancellationToken);

                    if (!existsNow)
                    {
                        throw;
                    }
                }
            }

            KnownBuckets.TryAdd(bucketName, 0);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new FileStorageException(
                $"Failed to ensure bucket '{bucketName}' exists.", ex);
        }
    }
}
