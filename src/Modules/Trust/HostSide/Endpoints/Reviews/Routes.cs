namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Reviews;

public static class Routes
{
    public const string Base = "/trust/reviews";

    public const string Own = $"{Base}/me";

    public const string Master = "/trust/masters/{masterId:guid}";

    public const string Profile = $"{Master}/profile";

    public const string MasterReviews = $"{Master}/reviews";
}