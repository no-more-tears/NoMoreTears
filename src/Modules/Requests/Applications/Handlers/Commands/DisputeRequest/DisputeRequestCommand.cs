using NoMoreTears.Modules.Requests.Domain.Enums;

namespace NoMoreTears.Modules.Requests.Applications.Handlers.Commands.DisputeRequest;

/// <summary>
///     Moves a request to dispute after Trust accepted a complaint (FR-TRS-04). Sent by the Requests consumers.
///     The subject is the party the complaint is about.
/// </summary>
public sealed record DisputeRequestCommand(
    Guid RequestId,
    Guid IncidentId,
    Guid SubjectId,
    InitiatorRole SubjectRole) : ICommand;