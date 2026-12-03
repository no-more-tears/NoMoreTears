namespace NoMoreTears.Modules.Dispatch.Contracts.Requests;

public sealed record WorkScheduleRequest(
    string TimeZoneId,
    IReadOnlyList<WorkingHoursRequest> Hours);