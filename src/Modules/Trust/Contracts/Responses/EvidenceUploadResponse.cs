namespace NoMoreTears.Modules.Trust.Contracts.Responses;

/// <summary>
///     File uploaded to be attached to a complaint or evidence.
/// </summary>
public sealed record EvidenceUploadResponse(
    Guid Id,
    string ContentType,
    long SizeInBytes,
    Guid? IncidentId,
    DateTimeOffset? UploadedAt);