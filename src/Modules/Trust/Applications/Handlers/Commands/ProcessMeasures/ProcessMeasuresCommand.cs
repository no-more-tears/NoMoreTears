namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.ProcessMeasures;

/// <summary>
///     Escalates temporary measures not reviewed in time and expires the ended ones.
/// </summary>
public sealed record ProcessMeasuresCommand(
    int BatchSize) : ICommand<int>;