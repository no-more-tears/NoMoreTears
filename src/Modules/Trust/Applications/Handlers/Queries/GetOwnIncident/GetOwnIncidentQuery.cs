using NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetOwnIncident;

/// <summary>
///     Incident of a party with the own evidence only.
/// </summary>
public sealed record GetOwnIncidentQuery(
    Guid UserId,
    Guid IncidentId) : IQuery<IncidentResponse>, ITrustParticipantRequest;