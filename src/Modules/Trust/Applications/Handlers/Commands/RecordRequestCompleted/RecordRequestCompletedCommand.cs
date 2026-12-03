namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.RecordRequestCompleted;

/// <summary>
///     Records the completion of a request from the event of Requests.
/// </summary>
public sealed record RecordRequestCompletedCommand(
    Guid RequestId,
    Guid ClientId,
    Guid MasterId,
    DateTimeOffset CompletedAt) : ICommand;