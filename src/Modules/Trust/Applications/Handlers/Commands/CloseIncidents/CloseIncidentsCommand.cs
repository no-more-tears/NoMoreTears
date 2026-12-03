namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.CloseIncidents;

/// <summary>
///     Closes decided incidents whose appeal window has passed.
/// </summary>
public sealed record CloseIncidentsCommand(
    int BatchSize) : ICommand<int>;