namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.AdvanceWaves;

/// <summary>
///     Opens the next wave of a batch of distributions whose wave window has passed. Sent by the background jobs.
/// </summary>
public sealed record AdvanceWavesCommand(
    int BatchSize) : ICommand<int>;