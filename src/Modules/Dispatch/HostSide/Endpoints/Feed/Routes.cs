namespace NoMoreTears.Modules.Dispatch.HostSide.Endpoints.Feed;

public static class Routes
{
    public const string Base = "/dispatch/feed";

    public const string Item = $"{Base}/{{requestId:guid}}";

    public const string Profile = "/dispatch/me";
}