namespace NoMoreTears.Modules.Dispatch.Contracts.Requests;

public sealed record WorkingHoursRequest(
    DayOfWeek Day,
    TimeOnly Start,
    TimeOnly End);