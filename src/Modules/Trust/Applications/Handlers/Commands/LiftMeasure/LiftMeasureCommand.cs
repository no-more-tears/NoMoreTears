namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.LiftMeasure;

/// <summary>
///     Human review lifts a temporary measure (FR-TRS-07).
/// </summary>
public sealed record LiftMeasureCommand(
    Guid ReviewerId,
    bool AsAdministrator,
    Guid MeasureId,
    string Justification) : ICommand<MeasureResponse>;