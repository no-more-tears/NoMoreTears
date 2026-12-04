namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.DeleteExpiredUploads;

/// <summary>
///     Deletes evidence files that were uploaded but never attached to a complaint or evidence.
/// </summary>
public sealed record DeleteExpiredUploadsCommand(
    int BatchSize) : ICommand<int>;
