namespace NoMoreTears.Modules.Trust.Contracts.Responses;

/// <summary>
///     Author of an action: the system, a participant, PlatformSupport or PlatformAdministrator.
/// </summary>
public sealed record ActorResponse(
    string Role,
    Guid? UserId);