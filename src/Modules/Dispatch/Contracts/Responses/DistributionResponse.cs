namespace NoMoreTears.Modules.Dispatch.Contracts.Responses;

/// <summary>
///     Distribution of one publication of a request with all planned candidates (for arbiters).
/// </summary>
public sealed record DistributionResponse(
    Guid Id,
    Guid RequestId,
    int PublicationNumber,
    bool IsRepublication,
    Guid CategoryId,
    CoordinatesResponse Location,
    Guid PolicyId,
    string Status,
    int CurrentWave,
    DateTimeOffset WaveOpenedAt,
    DateTimeOffset? NextWaveAt,
    DateTimeOffset AcceptanceDeadline,
    Guid? AcceptedMasterId,
    DateTimeOffset? AcceptedAt,
    DateTimeOffset? ExpectedArrivalAt,
    DateTimeOffset? WithdrawnAt,
    IReadOnlyList<CandidateResponse> Candidates,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? LastUpdatedAt);