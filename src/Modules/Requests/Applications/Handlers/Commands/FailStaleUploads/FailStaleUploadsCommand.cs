namespace NoMoreTears.Modules.Requests.Applications.Handlers.Commands.FailStaleUploads;

/// <summary>
///     Rejects a batch of photos that have waited for the check longer than <paramref name="MaxAge"/>
///     and schedules the removal of their files. Sent by the background jobs.
/// </summary>
public sealed record FailStaleUploadsCommand(
    TimeSpan MaxAge,
    int BatchSize) : ICommand<int>;
