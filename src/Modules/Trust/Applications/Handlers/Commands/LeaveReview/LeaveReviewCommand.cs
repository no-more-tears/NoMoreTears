using NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.LeaveReview;

/// <summary>
///     Client leaves a review of a completed request (FR-TRS-01).
/// </summary>
public sealed record LeaveReviewCommand(
    Guid ClientId,
    Guid RequestId,
    int Rating,
    string? Comment) : ICommand<ReviewResponse>, ITrustClientRequest;