namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.FinishAssignment;

/// <summary>
///     Frees the slot of an accepted request that ended in Requests: <see cref="Outcome"/> is <c>Completed</c>,
///     <c>NoShow</c>, <c>RefusedByMaster</c> (starts the cooldown) or <c>CancelledByClient</c>.
///     Sent by the Dispatch consumers.
/// </summary>
public sealed record FinishAssignmentCommand(
    Guid MasterId,
    Guid RequestId,
    string Outcome,
    DateTimeOffset FinishedAt) : ICommand;