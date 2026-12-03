namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.RecordRequestAccepted;

/// <summary>
///     Records the acceptance of a request from the event of Requests.
/// </summary>
public sealed record RecordRequestAcceptedCommand(
    Guid RequestId,
    Guid ClientId,
    Guid MasterId,
    DateTimeOffset AcceptedAt) : ICommand;