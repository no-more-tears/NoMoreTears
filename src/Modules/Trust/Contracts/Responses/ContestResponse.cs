namespace NoMoreTears.Modules.Trust.Contracts.Responses;

/// <summary>
///     Contest of a temporary measure by its subject.
/// </summary>
public sealed record ContestResponse(
    string Statement,
    DateTimeOffset SubmittedAt);