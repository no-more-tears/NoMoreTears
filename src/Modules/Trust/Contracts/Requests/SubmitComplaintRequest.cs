namespace NoMoreTears.Modules.Trust.Contracts.Requests;

/// <summary>
///     Complaint of a participant about a request (FR-TRS-03).
/// </summary>
public sealed record SubmitComplaintRequest(
    Guid RequestId,
    string Statement,
    IReadOnlyList<Guid>? FileIds);