using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NoMoreTears.Modules.Trust.Applications.Handlers.Commands.CloseIncidents;
using NoMoreTears.Modules.Trust.HostSide.BackgroundJobs.Configuration;

namespace NoMoreTears.Modules.Trust.HostSide.BackgroundJobs.Jobs;

/// <summary>
///     Closes decided incidents after the 7-day appeal window (FR-TRS-08); Requests settles the dispute.
/// </summary>
public sealed class IncidentClosingJob(
    IServiceScopeFactory scopeFactory,
    IOptions<TrustJobsOptions> options,
    ILogger<IncidentClosingJob> logger) : DeadlineJob(scopeFactory, logger)
{
    protected override TimeSpan Interval => options.Value.IncidentInterval;

    protected override int BatchSize => options.Value.BatchSize;

    protected override Task<int> RunBatchAsync(ISender sender, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sender);

        return sender.Send(new CloseIncidentsCommand(BatchSize), cancellationToken);
    }
}