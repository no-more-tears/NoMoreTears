using NoMoreTears.Modules.Dispatch.Contracts.Responses;

namespace NoMoreTears.Modules.Dispatch.Applications.Services.Abstractions;

/// <summary>
///     Feed of a master with the explanation of every position (FR-DSP-08, FR-DSP-09).
/// </summary>
public interface IFeedService
{
    /// <summary>
    ///     Returns the requests offered to the master, best score first.
    /// </summary>
    Task<FeedResponse> GetFeedAsync(
        Guid masterId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Returns one request of the feed with its score explanation.
    /// </summary>
    Task<FeedItemResponse> GetItemAsync(
        Guid masterId,
        Guid requestId,
        CancellationToken cancellationToken);
}