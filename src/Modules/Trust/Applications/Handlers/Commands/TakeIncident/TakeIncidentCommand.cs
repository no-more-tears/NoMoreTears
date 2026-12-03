namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.TakeIncident;

/// <summary>
///     Arbiter takes an incident into review: the first reaction (FR-TRS-05).
/// </summary>
public sealed record TakeIncidentCommand(
    Guid ArbiterId,
    Guid IncidentId) : ICommand<IncidentResponse>;