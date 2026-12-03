namespace NoMoreTears.Modules.Dispatch.HostSide.Endpoints.Policies;

public static class Routes
{
    public const string Base = "/dispatch/policies";

    public const string Current = $"{Base}/current";

    public const string Policy = $"{Base}/{{policyId:guid}}";
}