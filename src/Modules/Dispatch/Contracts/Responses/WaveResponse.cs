namespace NoMoreTears.Modules.Dispatch.Contracts.Responses;

public sealed record WaveResponse(
    int Number,
    double TopShare,
    int MinimumCandidates,
    int? WindowInMinutes,
    bool IsFinal);