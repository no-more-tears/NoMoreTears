namespace NoMoreTears.Modules.Dispatch.Contracts.Requests;

/// <summary>
///     Settings of one wave. The final wave has no <see cref="WindowInMinutes"/> and covers all candidates.
/// </summary>
public sealed record WaveRequest(
    int Number,
    double TopShare,
    int MinimumCandidates,
    int? WindowInMinutes);