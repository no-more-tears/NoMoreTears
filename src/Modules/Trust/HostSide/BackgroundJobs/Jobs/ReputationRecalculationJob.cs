using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NoMoreTears.Modules.Trust.Applications.Handlers.Commands.RecalculateReputations;
using NoMoreTears.Modules.Trust.HostSide.BackgroundJobs.Configuration;

namespace NoMoreTears.Modules.Trust.HostSide.BackgroundJobs.Jobs;

/// <summary>
///     Recalculates reputations older than a day: review weights decay and the 90-day indicators move (FR-TRS-02).
/// </summary>
public sealed class ReputationRecalculationJob(
    IServiceScopeFactory scopeFactory,
    IOptions<TrustJobsOptions> options,
    ILogger<ReputationRecalculationJob> logger) : DeadlineJob(scopeFactory, logger)
{
    protected override TimeSpan Interval => options.Value.ReputationInterval;

    protected override int BatchSize => options.Value.BatchSize;

    protected override Task<int> RunBatchAsync(ISender sender, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sender);

        return sender.Send(new RecalculateReputationsCommand(BatchSize), cancellationToken);
    }
}