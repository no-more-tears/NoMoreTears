using NoMoreTears.Modules.Requests.Domain.Aggregates;
using NoMoreTears.Shared.Postgres.Abstractions.Repositories;

namespace NoMoreTears.Modules.Requests.Applications.Services.Extensions;

/// <summary>
///     Postgres transaction-level advisory locks of the Requests module. A lock is held until the transaction of the
///     command ends, so it serializes only work that runs inside the unit of work.
/// </summary>
internal static class AdvisoryLocks
{
    /// <summary>
    ///     Expiration of requests whose acceptance deadline has passed.
    /// </summary>
    public const long ExpirationJob = 0x5245_5155_4558_5052;

    /// <summary>
    ///     Automatic completion of requests whose confirmation deadline has passed.
    /// </summary>
    public const long CompletionJob = 0x5245_5155_434F_4D50;

    /// <summary>
    ///     Rejection of photos that stayed in the check for too long.
    /// </summary>
    public const long StaleUploadsJob = 0x5245_5155_5550_4C44;

    private const string SingleKeySql = "SELECT pg_advisory_xact_lock({0})";
    private const string PairKeySql = "SELECT pg_advisory_xact_lock({0}, {1})";

    // Key space of the two-key form for the publication of requests of one client ("REQP").
    // The two-key and the single-key forms do not overlap in Postgres.
    private const int ClientPublicationSpace = 0x5245_5150;

    /// <summary>
    ///     Waits for the lock with the given key.
    /// </summary>
    public static Task LockAsync<TEntity>(
        this IRepository<TEntity, Guid> repository,
        long key,
        CancellationToken cancellationToken)
        where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(repository);

        return repository.ExecuteRawSqlAsync(SingleKeySql, cancellationToken, key);
    }

    /// <summary>
    ///     Serializes the publication of requests of one client, so that the limit of published requests
    ///     cannot be exceeded by concurrent publications.
    /// </summary>
    public static Task LockClientPublicationAsync(
        this IRepository<Request, Guid> requests,
        Guid clientId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(requests);

        return requests.ExecuteRawSqlAsync(PairKeySql, cancellationToken, ClientPublicationSpace, KeyOf(clientId));
    }

    // Folds the identifier into 32 bits; a collision only makes two clients wait for each other.
    private static int KeyOf(Guid identifier)
    {
        Span<byte> bytes = stackalloc byte[16];
        identifier.TryWriteBytes(bytes);

        return BitConverter.ToInt32(bytes[..4])
            ^ BitConverter.ToInt32(bytes[4..8])
            ^ BitConverter.ToInt32(bytes[8..12])
            ^ BitConverter.ToInt32(bytes[12..]);
    }
}
