namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.LiftSanction;

/// <summary>
///     PlatformSupport or PlatformAdministrator lifts an active sanction.
/// </summary>
public sealed record LiftSanctionCommand(
    Guid ReviewerId,
    bool AsAdministrator,
    Guid SanctionId,
    string Justification) : ICommand<SanctionResponse>;