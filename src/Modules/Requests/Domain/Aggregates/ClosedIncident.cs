using NoMoreTears.Modules.Requests.Domain.Exceptions;
using NoMoreTears.Shared.Domain;

namespace NoMoreTears.Modules.Requests.Domain.Aggregates;

/// <summary>
///     Incident of Trust that is already closed. Events of Trust are consumed from separate queues, so the opening
///     of an incident can arrive after its closing; the record keeps such a late opening from disputing the request.
///     The identifier is the identifier of the incident in Trust.
/// </summary>
public sealed class ClosedIncident : AuditableEntity<Guid>
{
    /// <summary>
    ///     Request the incident is about.
    /// </summary>
    public Guid RequestId { get; private set; }

    /// <summary>
    ///     Moment the closing was received.
    /// </summary>
    public DateTimeOffset ClosedAt { get; private set; }

    private ClosedIncident(
        Guid id,
        Guid requestId,
        DateTimeOffset closedAt)
    {
        Id = id;
        RequestId = requestId;
        ClosedAt = closedAt;
    }

    /// <summary>
    ///     Records that the incident is closed.
    /// </summary>
    public static ClosedIncident Create(
        Guid incidentId,
        Guid requestId,
        DateTimeOffset closedAt)
    {
        if (incidentId == Guid.Empty)
        {
            throw new InvalidIdentifierException(nameof(incidentId));
        }

        if (requestId == Guid.Empty)
        {
            throw new InvalidIdentifierException(nameof(requestId));
        }

        var incident = new ClosedIncident(incidentId, requestId, closedAt);
        incident.MarkAsCreated(closedAt);

        return incident;
    }
}
