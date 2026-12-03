using NoMoreTears.Modules.Trust.Contracts.Responses;
using NoMoreTears.Shared.Common.Pagination;

namespace NoMoreTears.Modules.Trust.Applications.Services.Abstractions;

/// <summary>
///     Reviews of completed requests (FR-TRS-01) and the reviews in the public profile.
/// </summary>
public interface IReviewService
{
    /// <summary>
    ///     Leaves a review of a completed request; it is frozen while the request has an open incident.
    /// </summary>
    Task<ReviewResponse> LeaveAsync(
        Guid clientId,
        Guid requestId,
        int rating,
        string? comment,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Returns reviews left by the client.
    /// </summary>
    Task<PagedResponse<ReviewResponse>> GetOwnPageAsync(
        Guid clientId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Returns verified reviews of a master without their authors.
    /// </summary>
    Task<PagedResponse<PublicReviewResponse>> GetMasterPageAsync(
        Guid masterId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);
}