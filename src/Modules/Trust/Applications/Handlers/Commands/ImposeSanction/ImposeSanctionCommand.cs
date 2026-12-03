namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.ImposeSanction;

/// <summary>
///     Arbiter imposes a sanction of the ladder on a party (FR-TRS-06).
/// </summary>
public sealed record ImposeSanctionCommand(
    Guid ArbiterId,
    Guid IncidentId,
    string SubjectRole,
    int Step,
    string Justification) : ICommand<SanctionResponse>;