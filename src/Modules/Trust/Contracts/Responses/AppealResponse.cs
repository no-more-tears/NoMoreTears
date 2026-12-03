namespace NoMoreTears.Modules.Trust.Contracts.Responses;

/// <summary>
///     Appeal against the decision.
/// </summary>
public sealed record AppealResponse(
    PartyResponse Appellant,
    string Statement,
    DateTimeOffset SubmittedAt);