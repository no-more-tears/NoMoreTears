namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.ApplyMeasure;

/// <summary>
///     Applies the effects of a Trust sanction or temporary measure to a master; <see cref="Kinds"/> are
///     <c>Restriction</c>, <c>WaveOneExclusion</c>, <c>Cooldown</c>, <c>AcceptanceThrottle</c> or
///     <c>StepUpVerification</c>. Sent by the Dispatch consumers.
/// </summary>
public sealed record ApplyMeasureCommand(
    Guid MasterId,
    Guid MeasureId,
    IReadOnlyList<string> Kinds,
    DateTimeOffset StartsAt,
    DateTimeOffset? EndsAt) : ICommand;