namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.ConfirmMeasure;

/// <summary>
///     Human review confirms a temporary measure (FR-TRS-07).
/// </summary>
public sealed record ConfirmMeasureCommand(
    Guid ReviewerId,
    bool AsAdministrator,
    Guid MeasureId,
    string Justification) : ICommand<MeasureResponse>;