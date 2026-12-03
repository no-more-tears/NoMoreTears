namespace NoMoreTears.Modules.Trust.Contracts.Responses;

/// <summary>
///     Review shown in the public profile of a master, without the client.
/// </summary>
public sealed record PublicReviewResponse(
    Guid Id,
    int Rating,
    string? Comment,
    DateTimeOffset? CreatedAt);