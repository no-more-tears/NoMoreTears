namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.RecordAutomationSuspected;

/// <summary>
///     Applies the suspected automation rule after an anomaly reported by Dispatch (FR-DSP-07).
/// </summary>
public sealed record RecordAutomationSuspectedCommand(
    Guid MasterId,
    Guid RequestId,
    DateTimeOffset SuspectedAt) : ICommand;