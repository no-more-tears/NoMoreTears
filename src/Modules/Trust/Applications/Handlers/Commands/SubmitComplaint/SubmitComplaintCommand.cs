using NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.SubmitComplaint;

/// <summary>
///     Participant complains about a request (FR-TRS-03, FR-TRS-04).
/// </summary>
public sealed record SubmitComplaintCommand(
    Guid UserId,
    Guid RequestId,
    Guid? SubjectId,
    string Statement,
    IReadOnlyList<Guid>? FileIds) : ICommand<IncidentResponse>, ITrustParticipantRequest;