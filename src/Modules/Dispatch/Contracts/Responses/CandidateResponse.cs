namespace NoMoreTears.Modules.Dispatch.Contracts.Responses;

public sealed record CandidateResponse(
    Guid MasterId,
    int Wave,
    bool IsNewcomer,
    DateTimeOffset? OfferedAt,
    ScoreResponse Score);