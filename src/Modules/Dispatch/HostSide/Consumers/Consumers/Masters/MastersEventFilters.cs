using NoMoreTears.Modules.Dispatch.Contracts.Requests;
using NoMoreTears.Modules.Masters.Contracts.Events;
using NoMoreTears.Modules.Masters.Contracts.Responses;

namespace NoMoreTears.Modules.Dispatch.HostSide.Consumers.Consumers.Masters;

/// <summary>
///     Translates the access of a master published by Masters into the terms of Dispatch (anti-corruption layer).
/// </summary>
internal static class MastersEventFilters
{
    private const string Verified = nameof(Verified);

    /// <summary>
    ///     Categories the master receives in the feed: the verified categories of a verified master with a verified
    ///     service area and access to the feed (FR-MST-03); none otherwise.
    /// </summary>
    public static IReadOnlyList<Guid> FeedCategoryIds(MasterAccessUpdatedEvent message)
    {
        ArgumentNullException.ThrowIfNull(message);

        var isVerified = string.Equals(message.Verification, Verified, StringComparison.Ordinal)
            && message.IsServiceAreaVerified
            && message.HasFeedAccess;

        return isVerified ? message.VerifiedCategoryIds : [];
    }

    public static ServiceAreaRequest ToServiceArea(ServiceAreaResponse serviceArea)
    {
        ArgumentNullException.ThrowIfNull(serviceArea);

        return new ServiceAreaRequest(
            serviceArea.Kind,
            serviceArea.Center is { } center ? ToCoordinates(center) : null,
            serviceArea.RadiusInKilometers,
            [.. serviceArea.Boundary.Select(ToCoordinates)]);
    }

    public static WorkScheduleRequest ToWorkSchedule(WorkScheduleResponse workSchedule)
    {
        ArgumentNullException.ThrowIfNull(workSchedule);

        return new WorkScheduleRequest(
            workSchedule.TimeZoneId,
            [.. workSchedule.Hours.Select(hours => new WorkingHoursRequest(hours.Day, hours.Start, hours.End))]);
    }

    private static CoordinatesRequest ToCoordinates(CoordinatesResponse coordinates) =>
        new(coordinates.Latitude, coordinates.Longitude);
}