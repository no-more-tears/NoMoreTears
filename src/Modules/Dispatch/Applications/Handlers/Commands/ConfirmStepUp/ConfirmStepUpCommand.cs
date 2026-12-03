namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.ConfirmStepUp;

/// <summary>
///     An arbiter confirms that a master suspected of automation is a human (section 4.2: until a human confirms).
/// </summary>
public sealed record ConfirmStepUpCommand(
    Guid MasterId,
    Guid ConfirmedBy) : ICommand<MasterDispatchResponse>;