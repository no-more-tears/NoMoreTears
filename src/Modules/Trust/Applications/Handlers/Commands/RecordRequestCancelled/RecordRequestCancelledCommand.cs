namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.RecordRequestCancelled;

/// <summary>
///     Records a cancellation by the client after the acceptance and applies the client abuse rule.
/// </summary>
public sealed record RecordRequestCancelledCommand(
    Guid RequestId,
    Guid ClientId,
    Guid MasterId,
    DateTimeOffset CancelledAt) : ICommand;