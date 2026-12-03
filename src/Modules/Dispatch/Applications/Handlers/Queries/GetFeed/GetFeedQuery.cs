using NoMoreTears.Modules.Dispatch.Applications.Handlers.Authorization;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetFeed;

/// <summary>
///     Returns the feed of the master, best score first (FR-DSP-08, FR-DSP-09).
/// </summary>
public sealed record GetFeedQuery(
    Guid MasterId) : IQuery<FeedResponse>, IDispatchMasterRequest;