namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.PlanExtendedDistribution;

/// <summary>
///     Plans a new distribution of an expired request extended by the client. Sent by the Dispatch consumers.
/// </summary>
public sealed record PlanExtendedDistributionCommand(
    Guid RequestId,
    DateTimeOffset ExtendedAt,
    DateTimeOffset AcceptanceDeadline) : ICommand;