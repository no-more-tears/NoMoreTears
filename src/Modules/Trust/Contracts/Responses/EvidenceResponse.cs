namespace NoMoreTears.Modules.Trust.Contracts.Responses;

/// <summary>
///     Evidence submitted by a party.
/// </summary>
public sealed record EvidenceResponse(
    Guid Id,
    PartyResponse SubmittedBy,
    string Statement,
    IReadOnlyList<EvidenceFileResponse> Files,
    DateTimeOffset SubmittedAt);