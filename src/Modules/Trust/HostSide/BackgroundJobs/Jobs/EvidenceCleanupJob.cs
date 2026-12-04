using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NoMoreTears.Modules.Trust.Applications.Handlers.Commands.DeleteExpiredUploads;
using NoMoreTears.Modules.Trust.HostSide.BackgroundJobs.Configuration;

namespace NoMoreTears.Modules.Trust.HostSide.BackgroundJobs.Jobs;

/// <summary>
///     Deletes uploaded evidence files that were never attached to a complaint or evidence.
/// </summary>
public sealed class EvidenceCleanupJob(
    IServiceScopeFactory scopeFactory,
    IOptions<TrustJobsOptions> options,
    ILogger<EvidenceCleanupJob> logger) : DeadlineJob(scopeFactory, logger)
{
    protected override TimeSpan Interval => options.Value.UploadCleanupInterval;

    protected override int BatchSize => options.Value.BatchSize;

    protected override Task<int> RunBatchAsync(ISender sender, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sender);

        return sender.Send(new DeleteExpiredUploadsCommand(BatchSize), cancellationToken);
    }
}
