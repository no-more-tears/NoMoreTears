namespace NoMoreTears.Modules.Masters.Applications.Handlers.Commands.AbandonFileUpload;

/// <summary>
///     Fails a staged file whose check did not succeed after all retries and removes its stored objects.
///     Sent by the Masters consumers when the check of the file faulted, not exposed over HTTP.
/// </summary>
public sealed record AbandonFileUploadCommand(
    Guid UploadId) : ICommand;