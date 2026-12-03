using NoMoreTears.Modules.Trust.Contracts.Responses;
using NoMoreTears.Shared.Common.Pagination;

namespace NoMoreTears.Modules.Trust.Applications.Services.Abstractions;

/// <summary>
///     Sanctions of the ladder (FR-TRS-06).
/// </summary>
public interface ISanctionService
{
    /// <summary>
    ///     Imposes a sanction on a party of an incident with a confirmed violation.
    /// </summary>
    Task<SanctionResponse> ImposeAsync(
        Guid arbiterId,
        Guid incidentId,
        string subjectRole,
        int step,
        string justification,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Lifts an active sanction.
    /// </summary>
    Task<SanctionResponse> LiftAsync(
        Guid reviewerId,
        bool asAdministrator,
        Guid sanctionId,
        string justification,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Returns sanctions of the user.
    /// </summary>
    Task<PagedResponse<SanctionResponse>> GetOwnPageAsync(
        Guid userId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Returns sanctions for PlatformSupport.
    /// </summary>
    Task<PagedResponse<SanctionResponse>> GetPageAsync(
        Guid? subjectId,
        bool? isActive,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);
}