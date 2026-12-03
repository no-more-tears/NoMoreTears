using NoMoreTears.Modules.Dispatch.Contracts.Requests;
using NoMoreTears.Modules.Dispatch.Domain.Enums;
using NoMoreTears.Modules.Dispatch.Domain.Exceptions;
using NoMoreTears.Modules.Dispatch.Domain.ValueObjects;

namespace NoMoreTears.Modules.Dispatch.Applications.Services.Mappings;

/// <summary>
///     Manual mapping of inputs to Dispatch value objects; the factories validate the values.
/// </summary>
internal static class InputMappings
{
    public static ServiceArea ToServiceArea(this ServiceAreaRequest area)
    {
        ArgumentNullException.ThrowIfNull(area);

        if (!Enum.TryParse<ServiceAreaKind>(area.Kind, ignoreCase: true, out var kind) || !Enum.IsDefined(kind))
        {
            throw new InvalidServiceAreaException("Service area must be either a circle (center and radius) or a polygon.");
        }

        if (kind is ServiceAreaKind.Radius)
        {
            if (area.Center is null || area.RadiusInKilometers is null)
            {
                throw new InvalidServiceAreaException("Service area must be either a circle (center and radius) or a polygon.");
            }

            return ServiceArea.Of(area.Center.ToCoordinates(), area.RadiusInKilometers.Value);
        }

        return ServiceArea.Of([.. (area.Boundary ?? []).Select(vertex => vertex.ToCoordinates())]);
    }

    public static WorkSchedule ToWorkSchedule(this WorkScheduleRequest schedule)
    {
        ArgumentNullException.ThrowIfNull(schedule);

        return WorkSchedule.Of(
            schedule.TimeZoneId,
            [.. (schedule.Hours ?? []).Select(interval => WorkingHours.Of(interval.Day, interval.Start, interval.End))]);
    }

    public static Coordinates ToCoordinates(this CoordinatesRequest point)
    {
        ArgumentNullException.ThrowIfNull(point);

        return Coordinates.Of(point.Latitude, point.Longitude);
    }

    public static ScoringWeights ToWeights(this ScoringWeightsRequest weights)
    {
        ArgumentNullException.ThrowIfNull(weights);

        return ScoringWeights.Of(weights.Reputation, weights.Proximity, weights.Reliability, weights.Fairness);
    }

    public static WaveSettings ToWave(this WaveRequest wave)
    {
        ArgumentNullException.ThrowIfNull(wave);

        return wave.WindowInMinutes is { } minutes
            ? WaveSettings.Of(wave.Number, wave.TopShare, wave.MinimumCandidates, TimeSpan.FromMinutes(minutes))
            : WaveSettings.Of(wave.Number);
    }

    public static NewcomerQuota ToQuota(this NewcomerQuotaRequest quota)
    {
        ArgumentNullException.ThrowIfNull(quota);

        return NewcomerQuota.Of(quota.Share, quota.CompletedRequestsThreshold);
    }

    public static MasterLimits ToLimits(this MasterLimitsRequest limits)
    {
        ArgumentNullException.ThrowIfNull(limits);

        return MasterLimits.Of(
            limits.ActiveRequestsLimit,
            TimeSpan.FromMinutes(limits.CooldownAfterRefusalInMinutes),
            limits.AcceptanceAttemptsPerMinute,
            TimeSpan.FromMinutes(limits.ThrottledAcceptanceIntervalInMinutes));
    }
}