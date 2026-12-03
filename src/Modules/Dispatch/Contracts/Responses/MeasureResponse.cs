namespace NoMoreTears.Modules.Dispatch.Contracts.Responses;

/// <summary>
///     Effect of a Trust measure on dispatching. <see cref="Id"/> is the Trust sanction or measure id.
/// </summary>
public sealed record MeasureResponse(
    Guid Id,
    string Kind,
    DateTimeOffset StartsAt,
    DateTimeOffset? EndsAt,
    DateTimeOffset? LiftedAt,
    bool IsActive);