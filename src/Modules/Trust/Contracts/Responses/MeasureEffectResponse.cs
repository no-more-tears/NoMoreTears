namespace NoMoreTears.Modules.Trust.Contracts.Responses;

/// <summary>
///     Effect of a temporary measure with its own duration, if any.
/// </summary>
public sealed record MeasureEffectResponse(
    string Kind,
    TimeSpan? Duration);