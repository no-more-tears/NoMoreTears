namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.RecalculateReputations;

/// <summary>
///     Recalculates reputations not calculated for a day.
/// </summary>
public sealed record RecalculateReputationsCommand(
    int BatchSize) : ICommand<int>;