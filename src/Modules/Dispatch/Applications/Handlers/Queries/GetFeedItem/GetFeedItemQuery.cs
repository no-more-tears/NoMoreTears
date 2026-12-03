using NoMoreTears.Modules.Dispatch.Applications.Handlers.Authorization;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetFeedItem;

/// <summary>
///     Returns one request of the feed of the master with the explanation of its score (FR-DSP-08).
/// </summary>
public sealed record GetFeedItemQuery(
    Guid MasterId,
    Guid RequestId) : IQuery<FeedItemResponse>, IDispatchMasterRequest;