namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.DecideAppeal;

/// <summary>
///     Administrator decides an appeal; the incident is closed (FR-TRS-08).
/// </summary>
public sealed record DecideAppealCommand(
    Guid AdministratorId,
    Guid IncidentId,
    string Outcome,
    string Justification) : ICommand<IncidentResponse>;