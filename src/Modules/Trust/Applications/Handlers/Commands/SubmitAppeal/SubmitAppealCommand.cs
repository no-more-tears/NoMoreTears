using NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.SubmitAppeal;

/// <summary>
///     Party appeals the decision once within 7 days (FR-TRS-08).
/// </summary>
public sealed record SubmitAppealCommand(
    Guid UserId,
    Guid IncidentId,
    string Statement) : ICommand<IncidentResponse>, ITrustParticipantRequest;