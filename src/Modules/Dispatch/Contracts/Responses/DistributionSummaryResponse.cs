namespace NoMoreTears.Modules.Dispatch.Contracts.Responses;

public sealed record DistributionSummaryResponse(
    Guid Id,
    Guid RequestId,
    int PublicationNumber,
    Guid CategoryId,
    string Status,
    int CurrentWave,
    int CandidatesCount,
    DateTimeOffset AcceptanceDeadline,
    Guid? AcceptedMasterId,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? LastUpdatedAt);