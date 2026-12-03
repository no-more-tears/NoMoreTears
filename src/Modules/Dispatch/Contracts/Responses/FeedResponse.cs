namespace NoMoreTears.Modules.Dispatch.Contracts.Responses;

/// <summary>
///     Feed of a master ordered by score; empty while <see cref="FeedStatusResponse.CanTakeOn"/> is <c>false</c>.
///     Clients refresh it on request, at most every <see cref="RefreshAfterSeconds"/> (FR-DSP-09).
/// </summary>
public sealed record FeedResponse(
    FeedStatusResponse Status,
    IReadOnlyList<FeedItemResponse> Items,
    int RefreshAfterSeconds);