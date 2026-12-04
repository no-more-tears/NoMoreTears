using NoMoreTears.Modules.Trust.Contracts.Responses;

namespace NoMoreTears.Modules.Trust.Applications.Services.Results;

/// <summary>
///     Outcome of one batch of due temporary measures.
/// </summary>
/// <param name="Processed">Number of escalated and expired measures.</param>
/// <param name="Expired">Measures that reached their end, so their effects end in the other modules.</param>
public sealed record MeasureProcessingResult(
    int Processed,
    IReadOnlyList<MeasureResponse> Expired);
