namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.RecordRequestFailed;

/// <summary>
///     Records a no-show or a refusal of the master and applies the automatic rules.
/// </summary>
public sealed record RecordRequestFailedCommand(
    Guid RequestId,
    Guid ClientId,
    Guid MasterId,
    string Outcome,
    DateTimeOffset FailedAt) : ICommand;