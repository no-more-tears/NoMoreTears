using NoMoreTears.Modules.Trust.Applications.Services.Results;
using NoMoreTears.Modules.Trust.Contracts.Responses;
using NoMoreTears.Shared.Common.Pagination;

namespace NoMoreTears.Modules.Trust.Applications.Services.Abstractions;

/// <summary>
///     Temporary measures of the automatic rules (FR-TRS-07).
/// </summary>
public interface IMeasureService
{
    /// <summary>
    ///     Returns measures applied to the user.
    /// </summary>
    Task<PagedResponse<MeasureResponse>> GetOwnPageAsync(
        Guid userId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Contests a measure on behalf of its subject.
    /// </summary>
    Task<MeasureResponse> ContestAsync(
        Guid userId,
        Guid measureId,
        string statement,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Returns measures for a human review.
    /// </summary>
    Task<PagedResponse<MeasureResponse>> GetPageAsync(
        string? status,
        string? rule,
        Guid? subjectId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Returns a measure.
    /// </summary>
    Task<MeasureResponse> GetAsync(
        Guid measureId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Confirms a measure after a human review.
    /// </summary>
    Task<MeasureResponse> ConfirmAsync(
        Guid reviewerId,
        bool asAdministrator,
        Guid measureId,
        string justification,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Lifts a measure after a human review.
    /// </summary>
    Task<MeasureResponse> LiftAsync(
        Guid reviewerId,
        bool asAdministrator,
        Guid measureId,
        string justification,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Escalates measures not reviewed in time and expires measures that reached their end. The expired ones are returned to be published.
    /// </summary>
    Task<MeasureProcessingResult> ProcessDueAsync(
        int batchSize,
        CancellationToken cancellationToken);
}