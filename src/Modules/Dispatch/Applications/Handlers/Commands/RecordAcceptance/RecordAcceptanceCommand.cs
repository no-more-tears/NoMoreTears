namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.RecordAcceptance;

/// <summary>
///     Records an acceptance made in Requests. Sent by the Dispatch consumers.
/// </summary>
public sealed record RecordAcceptanceCommand(
    Guid RequestId,
    Guid MasterId,
    DateTimeOffset AcceptedAt,
    DateTimeOffset ExpectedArrivalAt) : ICommand;