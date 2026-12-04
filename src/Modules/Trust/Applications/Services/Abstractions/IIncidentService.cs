using NoMoreTears.Modules.Trust.Applications.Services.Results;
using NoMoreTears.Modules.Trust.Contracts.Responses;
using NoMoreTears.Shared.Common.Pagination;

namespace NoMoreTears.Modules.Trust.Applications.Services.Abstractions;

/// <summary>
///     Complaints, incidents, evidence, decisions and appeals (FR-TRS-03, 04, 05, 08, 11).
/// </summary>
public interface IIncidentService
{
    /// <summary>
    ///     Opens an incident from a complaint of a participant and freezes the review of the request.
    /// </summary>
    Task<IncidentResult> SubmitComplaintAsync(
        Guid userId,
        Guid requestId,
        Guid? subjectId,
        string statement,
        IReadOnlyList<Guid>? fileIds,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Adds evidence of a party during the evidence collection.
    /// </summary>
    Task<IncidentResponse> SubmitEvidenceAsync(
        Guid userId,
        Guid incidentId,
        string statement,
        IReadOnlyList<Guid>? fileIds,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Appeals the decision on behalf of a party.
    /// </summary>
    Task<IncidentResponse> SubmitAppealAsync(
        Guid userId,
        Guid incidentId,
        string statement,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Returns incidents where the user is a party.
    /// </summary>
    Task<PagedResponse<IncidentSummaryResponse>> GetOwnPageAsync(
        Guid userId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Returns an incident of a party with the own evidence only.
    /// </summary>
    Task<IncidentResponse> GetOwnAsync(
        Guid userId,
        Guid incidentId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Returns the queue of incidents for arbiters.
    /// </summary>
    Task<PagedResponse<IncidentSummaryResponse>> GetPageAsync(
        string? status,
        string? kind,
        Guid? participantId,
        Guid? requestId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Returns an incident with all active measures and sanctions of the subject.
    /// </summary>
    Task<IncidentCaseResponse> GetCaseAsync(
        Guid incidentId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Records the first reaction of an arbiter.
    /// </summary>
    Task<IncidentResponse> TakeIntoReviewAsync(
        Guid arbiterId,
        Guid incidentId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Makes the arbitration decision: the arbiter who took the incident, or PlatformAdministrator instead of them.
    /// </summary>
    Task<IncidentResponse> DecideAsync(
        Guid arbiterId,
        bool asAdministrator,
        Guid incidentId,
        string outcome,
        string justification,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Decides the appeal and closes the incident; an overturned violation annuls its sanctions.
    /// </summary>
    Task<IncidentResult> DecideAppealAsync(
        Guid administratorId,
        Guid incidentId,
        string outcome,
        string justification,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Closes decided incidents whose appeal window has passed.
    /// </summary>
    Task<IReadOnlyList<IncidentResult>> CloseDueAsync(
        int batchSize,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Returns the content of an evidence file.
    /// </summary>
    Task<FileContentResponse> GetEvidenceFileAsync(
        Guid incidentId,
        Guid evidenceId,
        int fileIndex,
        CancellationToken cancellationToken);
}