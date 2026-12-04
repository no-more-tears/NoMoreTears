namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.DecideIncident;

/// <summary>
///     Arbiter decides an incident with the mandatory justification (FR-TRS-05).
/// </summary>
public sealed record DecideIncidentCommand(
    Guid ArbiterId,
    bool AsAdministrator,
    Guid IncidentId,
    string Outcome,
    string Justification) : ICommand<IncidentResponse>;