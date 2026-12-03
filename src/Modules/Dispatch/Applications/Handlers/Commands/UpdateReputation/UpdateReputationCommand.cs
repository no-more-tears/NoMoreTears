namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.UpdateReputation;

/// <summary>
///     Replaces the reputation of a master recalculated by Trust. Sent by the Dispatch consumers.
/// </summary>
public sealed record UpdateReputationCommand(
    Guid MasterId,
    double Reputation,
    DateTimeOffset CalculatedAt) : ICommand;