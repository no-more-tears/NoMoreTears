namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.LiftMeasure;

/// <summary>
///     Lifts all effects of a Trust sanction or temporary measure. Sent by the Dispatch consumers.
/// </summary>
public sealed record LiftMeasureCommand(
    Guid MasterId,
    Guid MeasureId,
    DateTimeOffset LiftedAt) : ICommand;