using NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.SubmitEvidence;

/// <summary>
///     Party adds evidence during the 48-hour collection.
/// </summary>
public sealed record SubmitEvidenceCommand(
    Guid UserId,
    Guid IncidentId,
    string Statement,
    IReadOnlyList<Guid>? FileIds) : ICommand<IncidentResponse>, ITrustParticipantRequest;