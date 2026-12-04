namespace NoMoreTears.Modules.Trust.Contracts.Requests;

/// <summary>
///     Complaint of a participant about a request (FR-TRS-03).
///     <c>SubjectId</c> names the counterparty when the request had several masters (it was republished);
///     without it the complaint is about the counterparty of the latest acceptance.
/// </summary>
public sealed record SubmitComplaintRequest(
    Guid RequestId,
    string Statement,
    IReadOnlyList<Guid>? FileIds,
    Guid? SubjectId = null);