namespace NoMoreTears.Modules.Dispatch.HostSide.Endpoints.Support;

public static class Routes
{
    public const string Base = "/dispatch/support";

    public const string Distributions = $"{Base}/distributions";

    public const string Distribution = $"{Distributions}/{{distributionId:guid}}";

    public const string Master = $"{Base}/masters/{{masterId:guid}}";

    public const string ConfirmStepUp = $"{Master}/confirm-step-up";
}