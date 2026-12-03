using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NoMoreTears.Modules.Trust.Applications.Handlers.Commands.ProcessMeasures;
using NoMoreTears.Modules.Trust.HostSide.BackgroundJobs.Configuration;

namespace NoMoreTears.Modules.Trust.HostSide.BackgroundJobs.Jobs;

/// <summary>
///     Escalates temporary measures not reviewed by a human in time to PlatformAdministrator and expires the ended ones (FR-TRS-07).
/// </summary>
public sealed class MeasureReviewJob(
    IServiceScopeFactory scopeFactory,
    IOptions<TrustJobsOptions> options,
    ILogger<MeasureReviewJob> logger) : DeadlineJob(scopeFactory, logger)
{
    protected override TimeSpan Interval => options.Value.MeasureInterval;

    protected override int BatchSize => options.Value.BatchSize;

    protected override Task<int> RunBatchAsync(ISender sender, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sender);

        return sender.Send(new ProcessMeasuresCommand(BatchSize), cancellationToken);
    }
}