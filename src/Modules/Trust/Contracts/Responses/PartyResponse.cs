namespace NoMoreTears.Modules.Trust.Contracts.Responses;

/// <summary>
///     Participant of a request: role and user.
/// </summary>
public sealed record PartyResponse(
    string Role,
    Guid UserId);