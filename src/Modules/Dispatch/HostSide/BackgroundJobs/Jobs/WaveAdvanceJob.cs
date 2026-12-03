using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.AdvanceWaves;
using NoMoreTears.Modules.Dispatch.HostSide.BackgroundJobs.Configuration;

namespace NoMoreTears.Modules.Dispatch.HostSide.BackgroundJobs.Jobs;

/// <summary>
///     Opens the next wave of distributions whose wave window has passed without an acceptance (FR-DSP-04).
/// </summary>
public sealed class WaveAdvanceJob(
    IServiceScopeFactory scopeFactory,
    IOptions<DispatchJobsOptions> options,
    ILogger<WaveAdvanceJob> logger) : DeadlineJob(scopeFactory, logger)
{
    protected override TimeSpan Interval => options.Value.WaveInterval;

    protected override int BatchSize => options.Value.BatchSize;

    protected override Task<int> RunBatchAsync(ISender sender, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sender);

        return sender.Send(new AdvanceWavesCommand(BatchSize), cancellationToken);
    }
}