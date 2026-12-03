using NoMoreTears.Modules.Dispatch.Contracts.Requests;
using NoMoreTears.Modules.Dispatch.Contracts.Responses;
using NoMoreTears.Shared.Common.Pagination;

namespace NoMoreTears.Modules.Dispatch.Applications.Services.Abstractions;

/// <summary>
///     Versions of the dispatch parameters, configurable without a release (FR-DSP-02, FR-DSP-03).
/// </summary>
public interface IPolicyService
{
    /// <summary>
    ///     Returns the version in effect now.
    /// </summary>
    Task<DispatchPolicyResponse> GetCurrentAsync(CancellationToken cancellationToken);

    Task<DispatchPolicyResponse> GetAsync(
        Guid policyId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Returns a page of versions, latest effective first (the audit trail of changes).
    /// </summary>
    Task<PagedResponse<DispatchPolicyResponse>> GetPageAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Creates a version that takes effect at the given moment or immediately.
    /// </summary>
    Task<DispatchPolicyResponse> CreateAsync(
        CreatePolicyRequest request,
        CancellationToken cancellationToken);
}