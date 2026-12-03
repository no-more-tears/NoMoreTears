namespace NoMoreTears.Modules.Trust.Contracts.Responses;

/// <summary>
///     Review of a request.
/// </summary>
public sealed record ReviewResponse(
    Guid Id,
    Guid RequestId,
    Guid ClientId,
    Guid MasterId,
    int Rating,
    string? Comment,
    string Status,
    double Weight,
    bool CountsTowardReputation,
    DateTimeOffset? CreatedAt);