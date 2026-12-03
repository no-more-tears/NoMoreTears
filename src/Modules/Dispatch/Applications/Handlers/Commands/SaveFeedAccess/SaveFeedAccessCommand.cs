using NoMoreTears.Modules.Dispatch.Contracts.Requests;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.SaveFeedAccess;

/// <summary>
///     Replaces the feed access of a master published by Masters. Sent by the Dispatch consumers.
/// </summary>
public sealed record SaveFeedAccessCommand(
    Guid MasterId,
    IReadOnlyList<Guid> CategoryIds,
    ServiceAreaRequest ServiceArea,
    WorkScheduleRequest WorkSchedule,
    bool IsAvailable,
    DateTimeOffset? SuspendedUntil,
    DateTimeOffset ChangedAt) : ICommand;