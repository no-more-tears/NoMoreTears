using NoMoreTears.Modules.Dispatch.Contracts.Responses;

namespace NoMoreTears.Modules.Dispatch.Applications.Services.Results;

/// <summary>
///     Wave that was just opened with the masters of the wave who may be offered the request now
///     (available, working, not suspended and able to take on more requests).
/// </summary>
/// <param name="Distribution">Distribution after the wave was opened.</param>
/// <param name="MasterIds">Masters of the wave to announce the request to; others see it in the feed once they can take it.</param>
public sealed record WaveOffer(
    DistributionResponse Distribution,
    IReadOnlyList<Guid> MasterIds);
