using NoMoreTears.Modules.Trust.Domain.Enums;
using NoMoreTears.Modules.Trust.Domain.Exceptions;
using NoMoreTears.Modules.Trust.Domain.ValueObjects;
using NoMoreTears.Shared.Domain;

namespace NoMoreTears.Modules.Trust.Domain.Aggregates;

/// <summary>
///     One acceptance of a request as Trust sees it, kept from the events of Requests (conformist).
///     A republished request is accepted again, so one request can have several records.
/// </summary>
public sealed class RequestRecord : AuditableEntity<Guid>
{
    /// <summary>
    ///     Request in the Requests module.
    /// </summary>
    public Guid RequestId { get; }

    /// <summary>
    ///     Client of the request.
    /// </summary>
    public Guid ClientId { get; }

    /// <summary>
    ///     Master who accepted the request.
    /// </summary>
    public Guid MasterId { get; }

    /// <summary>
    ///     Moment of the acceptance.
    /// </summary>
    public DateTimeOffset AcceptedAt { get; private set; }

    /// <summary>
    ///     State of the request relevant for reviews and complaints.
    /// </summary>
    public RequestState State { get; private set; }

    /// <summary>
    ///     How the acceptance ended.
    /// </summary>
    public RequestOutcome? Outcome { get; private set; }

    /// <summary>
    ///     Moment the acceptance ended.
    /// </summary>
    public DateTimeOffset? FinishedAt { get; private set; }

    /// <summary>
    ///     Whether the acceptance has ended.
    /// </summary>
    public bool IsFinished => Outcome is not null;

    private RequestRecord(
        Guid id,
        Guid requestId,
        Guid clientId,
        Guid masterId,
        DateTimeOffset acceptedAt)
    {
        Id = id;
        RequestId = requestId;
        ClientId = clientId;
        MasterId = masterId;
        AcceptedAt = acceptedAt;
        State = RequestState.InProgress;
    }

    /// <summary>
    ///     Records the acceptance of a request by a master.
    /// </summary>
    public static RequestRecord Accept(
        Guid requestId,
        Guid clientId,
        Guid masterId,
        DateTimeOffset acceptedAt)
    {
        if (requestId == Guid.Empty || clientId == Guid.Empty || masterId == Guid.Empty)
        {
            throw new InvalidRequestSnapshotException("Request, client and master identifiers must not be empty.");
        }

        if (clientId == masterId)
        {
            throw new InvalidRequestSnapshotException("The client and the master must be different users.");
        }

        var record = new RequestRecord(Guid.CreateVersion7(acceptedAt), requestId, clientId, masterId, acceptedAt);
        record.MarkAsCreated(acceptedAt);

        return record;
    }

    /// <summary>
    ///     Records the completion. Returns false when the acceptance has already ended.
    /// </summary>
    public bool Complete(DateTimeOffset completedAt)
    {
        return Finish(RequestState.Completed, RequestOutcome.Completed, completedAt);
    }

    /// <summary>
    ///     Records a failure: a no-show reported by the client or a refusal of the master.
    ///     Returns false when the acceptance has already ended.
    /// </summary>
    public bool Fail(
        RequestOutcome outcome,
        DateTimeOffset failedAt)
    {
        if (outcome is not (RequestOutcome.NoShow or RequestOutcome.RefusedByMaster))
        {
            throw new ArgumentOutOfRangeException(nameof(outcome), outcome, "A failure is a no-show or a refusal of the master.");
        }

        return Finish(RequestState.Failed, outcome, failedAt);
    }

    /// <summary>
    ///     Records the cancellation by the client after the acceptance. Returns false when the acceptance has already ended.
    /// </summary>
    public bool CancelByClient(DateTimeOffset cancelledAt)
    {
        return Finish(RequestState.Other, RequestOutcome.CancelledByClient, cancelledAt);
    }

    /// <summary>
    ///     Whether the record was started by its end because the acceptance event came later:
    ///     its acceptance moment is the finish moment until the acceptance arrives.
    /// </summary>
    public bool IsStartedByFinish => IsFinished && AcceptedAt == FinishedAt;

    /// <summary>
    ///     Sets the real acceptance moment of a record started by its end (the events came out of order).
    /// </summary>
    public void CorrectAcceptance(
        DateTimeOffset acceptedAt,
        DateTimeOffset correctedAt)
    {
        if (!IsStartedByFinish || acceptedAt > AcceptedAt)
        {
            throw new InvalidRequestSnapshotException("Only a record started by its end can get an earlier acceptance moment.");
        }

        AcceptedAt = acceptedAt;
        MarkAsUpdated(correctedAt);
    }

    /// <summary>
    ///     Returns the request as the reviews and complaints of Trust see it.
    /// </summary>
    public RequestSnapshot ToSnapshot()
    {
        var finishedAt = State is RequestState.Completed or RequestState.Failed ? FinishedAt : null;

        return RequestSnapshot.Of(RequestId, ClientId, MasterId, State, finishedAt);
    }

    /// <summary>
    ///     Returns the role of the user in the request, or null if the user is not a participant.
    /// </summary>
    public Party? PartyOf(Guid userId)
    {
        if (userId == ClientId)
        {
            return Party.Of(PartyRole.Client, userId);
        }

        return userId == MasterId ? Party.Of(PartyRole.Master, userId) : null;
    }

    private bool Finish(
        RequestState state,
        RequestOutcome outcome,
        DateTimeOffset finishedAt)
    {
        if (IsFinished)
        {
            return false;
        }

        State = state;
        Outcome = outcome;
        FinishedAt = finishedAt;
        MarkAsUpdated(finishedAt);

        return true;
    }
}