using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NoMoreTears.Modules.Requests.Applications.Handlers.Commands.FailStaleUploads;
using NoMoreTears.Modules.Requests.HostSide.BackgroundJobs.Configuration;

namespace NoMoreTears.Modules.Requests.HostSide.BackgroundJobs.Jobs;

/// <summary>
///     Rejects photos stuck in the check, so they stop counting against the photo limit of the request
///     and their files are removed.
/// </summary>
public sealed class StaleUploadJob(
    IServiceScopeFactory scopeFactory,
    IOptions<RequestJobsOptions> options,
    ILogger<StaleUploadJob> logger) : DeadlineJob(scopeFactory, logger)
{
    protected override TimeSpan Interval => options.Value.StaleUploadInterval;

    protected override int BatchSize => options.Value.BatchSize;

    protected override Task<int> RunBatchAsync(ISender sender, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sender);

        return sender.Send(new FailStaleUploadsCommand(options.Value.StaleUploadAge, BatchSize), cancellationToken);
    }
}
