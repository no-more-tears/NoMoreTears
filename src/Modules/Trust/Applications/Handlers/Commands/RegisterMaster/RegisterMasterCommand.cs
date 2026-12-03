namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.RegisterMaster;

/// <summary>
///     Starts the reputation of a new master from the profile event of Masters.
/// </summary>
public sealed record RegisterMasterCommand(
    Guid MasterId,
    DateTimeOffset RegisteredAt) : ICommand;