using NoMoreTears.Modules.Dispatch.Applications.Services.Results;
using NoMoreTears.Modules.Dispatch.Contracts.Responses;
using NoMoreTears.Shared.Common.Pagination;

namespace NoMoreTears.Modules.Dispatch.Applications.Services.Abstractions;

/// <summary>
///     Distribution of published requests to the feeds of masters in waves (FR-DSP-01 – FR-DSP-03).
/// </summary>
public interface IDistributionService
{
    /// <summary>
    ///     Plans the distribution of a published or republished request and opens wave 1.
    ///     Returns <c>null</c> when the publication is already accepted or its deadline has passed.
    /// </summary>
    Task<DistributionResponse?> PlanAsync(
        Guid requestId,
        int publicationNumber,
        Guid categoryId,
        double latitude,
        double longitude,
        DateTimeOffset publishedAt,
        DateTimeOffset acceptanceDeadline,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Plans a new distribution of an expired request extended by the client.
    ///     Returns <c>null</c> when Dispatch has never distributed the request.
    /// </summary>
    Task<DistributionResponse?> PlanExtensionAsync(
        Guid requestId,
        DateTimeOffset extendedAt,
        DateTimeOffset acceptanceDeadline,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Withdraws the open distribution of a request that expired or was cancelled before acceptance.
    /// </summary>
    Task WithdrawAsync(
        Guid requestId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Records an acceptance made in Requests: closes the distribution, takes the request on and checks
    ///     the reaction time for automation (FR-DSP-07).
    /// </summary>
    Task<AcceptanceRecord> RecordAcceptanceAsync(
        Guid requestId,
        Guid masterId,
        DateTimeOffset acceptedAt,
        DateTimeOffset expectedArrivalAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Opens the next wave of a batch of distributions whose wave window has passed.
    /// </summary>
    Task<IReadOnlyList<DistributionResponse>> AdvanceDueWavesAsync(
        int batchSize,
        CancellationToken cancellationToken);

    Task<DistributionResponse> GetAsync(
        Guid distributionId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Returns a page of distributions, latest first.
    /// </summary>
    Task<PagedResponse<DistributionSummaryResponse>> GetPageAsync(
        Guid? requestId,
        Guid? masterId,
        string? status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);
}