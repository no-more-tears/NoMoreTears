namespace NoMoreTears.Modules.Trust.Contracts.Requests;

/// <summary>
///     Justification of a review action of PlatformSupport or PlatformAdministrator.
/// </summary>
public sealed record JustificationRequest(
    string Justification);