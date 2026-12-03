using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using NoMoreTears.Modules.Dispatch.Domain.Enums;
using NoMoreTears.Modules.Dispatch.Domain.ValueObjects;

namespace NoMoreTears.Modules.Dispatch.Infrastructures.DataAccess.DbContexts.Conversions;

/// <summary>
///     Converts value objects with nested collections to <c>jsonb</c> and back.
///     Restoring goes through the factories of the value objects, so stored data is validated by the domain.
/// </summary>
internal static class ValueObjectJson
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    /// <summary>
    ///     Compares wave plans by their waves, so an unchanged plan is not written again.
    /// </summary>
    public static ValueComparer<IReadOnlyList<WaveSettings>> WavePlanComparer { get; } = new(
        (left, right) => left == right || (left != null && right != null && left.SequenceEqual(right)),
        plan => plan.Aggregate(0, (hash, wave) => HashCode.Combine(hash, wave)),
        plan => plan);

    public static string SerializeServiceArea(ServiceArea area)
    {
        var data = area.Kind is ServiceAreaKind.Radius
            ? new ServiceAreaData(area.Kind, ToData(area.Center), area.ReachInKilometers, [])
            : new ServiceAreaData(area.Kind, null, null, [.. area.Boundary.Select(ToData)]);

        return JsonSerializer.Serialize(data, Options);
    }

    public static ServiceArea DeserializeServiceArea(string json)
    {
        var data = JsonSerializer.Deserialize<ServiceAreaData>(json, Options)
            ?? throw new JsonException("Service area is empty.");

        return data.Kind is ServiceAreaKind.Radius
            ? ServiceArea.Of(FromData(data.Center!), data.RadiusInKilometers!.Value)
            : ServiceArea.Of([.. data.Boundary.Select(FromData)]);
    }

    public static string SerializeWorkSchedule(WorkSchedule schedule)
    {
        var data = new WorkScheduleData(
            schedule.TimeZoneId,
            [.. schedule.Hours.Select(interval => new WorkingHoursData(interval.Day, interval.Start, interval.End))]);

        return JsonSerializer.Serialize(data, Options);
    }

    public static WorkSchedule DeserializeWorkSchedule(string json)
    {
        var data = JsonSerializer.Deserialize<WorkScheduleData>(json, Options)
            ?? throw new JsonException("Work schedule is empty.");

        return WorkSchedule.Of(
            data.TimeZoneId,
            [.. data.Hours.Select(interval => WorkingHours.Of(interval.Day, interval.Start, interval.End))]);
    }

    public static string SerializeWavePlan(IReadOnlyList<WaveSettings> waves)
    {
        var data = waves
            .Select(wave => new WaveData(wave.Number, wave.TopShare, wave.MinimumCandidates, wave.Window))
            .ToArray();

        return JsonSerializer.Serialize(data, Options);
    }

    public static IReadOnlyList<WaveSettings> DeserializeWavePlan(string json)
    {
        var data = JsonSerializer.Deserialize<WaveData[]>(json, Options)
            ?? throw new JsonException("Wave plan is empty.");

        return
        [
            .. data.Select(wave => wave.Window is { } window
                ? WaveSettings.Of(wave.Number, wave.TopShare, wave.MinimumCandidates, window)
                : WaveSettings.Of(wave.Number))
        ];
    }

    private static CoordinatesData ToData(Coordinates point) => new(point.Latitude, point.Longitude);

    private static Coordinates FromData(CoordinatesData point) => Coordinates.Of(point.Latitude, point.Longitude);

    private sealed record CoordinatesData(double Latitude, double Longitude);

    private sealed record ServiceAreaData(
        ServiceAreaKind Kind,
        CoordinatesData? Center,
        double? RadiusInKilometers,
        CoordinatesData[] Boundary);

    private sealed record WorkingHoursData(DayOfWeek Day, TimeOnly Start, TimeOnly End);

    private sealed record WorkScheduleData(string TimeZoneId, WorkingHoursData[] Hours);

    private sealed record WaveData(int Number, double TopShare, int MinimumCandidates, TimeSpan? Window);
}