namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetEvidenceFile;

/// <summary>
///     Content of an evidence file for an arbiter.
/// </summary>
public sealed record GetEvidenceFileQuery(
    Guid IncidentId,
    Guid EvidenceId,
    int FileIndex) : IQuery<FileContentResponse>;