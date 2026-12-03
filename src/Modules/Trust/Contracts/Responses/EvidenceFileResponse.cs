namespace NoMoreTears.Modules.Trust.Contracts.Responses;

/// <summary>
///     File of evidence. Index addresses the file within the evidence.
/// </summary>
public sealed record EvidenceFileResponse(
    int Index,
    string ContentType,
    long SizeInBytes);