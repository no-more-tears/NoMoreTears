namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.WithdrawDistribution;

/// <summary>
///     Withdraws the request from all feeds after it expired or was cancelled before acceptance.
///     Sent by the Dispatch consumers.
/// </summary>
public sealed record WithdrawDistributionCommand(
    Guid RequestId) : ICommand;