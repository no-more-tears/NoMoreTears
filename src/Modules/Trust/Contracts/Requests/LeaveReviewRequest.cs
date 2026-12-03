namespace NoMoreTears.Modules.Trust.Contracts.Requests;

/// <summary>
///     Review of a completed request.
/// </summary>
public sealed record LeaveReviewRequest(
    Guid RequestId,
    int Rating,
    string? Comment);