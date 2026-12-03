using NoMoreTears.Modules.Trust.Applications.Services.Results;
using NoMoreTears.Modules.Trust.Contracts.Responses;

namespace NoMoreTears.Modules.Trust.Applications.Services.Abstractions;

/// <summary>
///     Fraud signals and automatic rules computed from the events of Requests and Dispatch (FR-TRS-10).
/// </summary>
public interface ISignalService
{
    /// <summary>
    ///     Records the acceptance of a request.
    /// </summary>
    Task RecordAcceptedAsync(
        Guid requestId,
        Guid clientId,
        Guid masterId,
        DateTimeOffset acceptedAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Records the completion of a request.
    /// </summary>
    Task RecordCompletedAsync(
        Guid requestId,
        Guid clientId,
        Guid masterId,
        DateTimeOffset completedAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Records a no-show or a refusal of the master and applies the rules of masters.
    /// </summary>
    Task<SignalResult> RecordFailedAsync(
        Guid requestId,
        Guid clientId,
        Guid masterId,
        string outcome,
        DateTimeOffset failedAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Records a cancellation by the client after the acceptance and applies the client abuse rule.
    /// </summary>
    Task<SignalResult> RecordCancelledAsync(
        Guid requestId,
        Guid clientId,
        Guid masterId,
        DateTimeOffset cancelledAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Applies the suspected automation rule after an anomaly reported by Dispatch.
    /// </summary>
    Task<SignalResult> RecordAutomationSuspectedAsync(
        Guid masterId,
        Guid requestId,
        DateTimeOffset suspectedAt,
        CancellationToken cancellationToken);
}