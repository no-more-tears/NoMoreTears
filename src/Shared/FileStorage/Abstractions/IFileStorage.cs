namespace NoMoreTears.Shared.FileStorage.Abstractions;

public interface IFileStorage
{
    Task UploadFileAsync(
        Stream payload,
        string bucketName,
        string fileName,
        string contentType,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Downloads a file into memory; the returned stream is positioned at 0 and owned by the caller.
    /// </summary>
    /// <remarks>
    ///     The buffer is allocated once with the size of the object. Objects larger than
    ///     <c>FileStorageSettings:MaxInMemoryDownloadSizeInBytes</c> are rejected with a <c>FileStorageException</c>;
    ///     use <see cref="OpenReadAsync"/> for files that do not have to be inspected in memory.
    /// </remarks>
    /// <exception cref="Exceptions.FileNotFoundInStorageException">The file or the bucket does not exist.</exception>
    Task<MemoryStream> DownloadFileAsync(
        string bucketName,
        string fileName,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Downloads a file into a readable, seekable stream positioned at 0 and owned by the caller.
    ///     Small files are kept in memory, larger ones in a temporary file that is deleted when the stream is disposed.
    /// </summary>
    /// <exception cref="Exceptions.FileNotFoundInStorageException">The file or the bucket does not exist.</exception>
    Task<Stream> OpenReadAsync(
        string bucketName,
        string fileName,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Removes a file. Removing a file that does not exist succeeds, so the call is idempotent.
    /// </summary>
    Task DeleteFileAsync(
        string bucketName,
        string fileName,
        CancellationToken cancellationToken);
}
