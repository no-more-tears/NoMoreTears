namespace NoMoreTears.Modules.Masters.Contracts.Responses;

/// <summary>
///     One source of the verification hold. <see cref="MeasureId"/> is the temporary measure of Trust
///     that placed it; it is empty for the manual hold of PlatformSupport.
/// </summary>
public sealed record VerificationHoldResponse(
    Guid? MeasureId,
    string Reason,
    DateTimeOffset PlacedAt);
