namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetIncident;

/// <summary>
///     Incident for an arbiter with the active measures and sanctions of the subject.
/// </summary>
public sealed record GetIncidentQuery(
    Guid IncidentId) : IQuery<IncidentCaseResponse>;