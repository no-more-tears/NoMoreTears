namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Measures;

public static class Routes
{
    public const string Base = "/trust/measures";

    public const string Measure = $"{Base}/{{measureId:guid}}";

    public const string Contest = $"{Measure}/contest";

    public const string Sanctions = "/trust/sanctions";
}