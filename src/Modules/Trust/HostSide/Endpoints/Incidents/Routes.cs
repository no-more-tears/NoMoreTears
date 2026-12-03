namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Incidents;

public static class Routes
{
    public const string Complaints = "/trust/complaints";

    public const string EvidenceFiles = "/trust/evidence-files";

    public const string Base = "/trust/incidents";

    public const string Incident = $"{Base}/{{incidentId:guid}}";

    public const string Evidence = $"{Incident}/evidence";

    public const string Appeal = $"{Incident}/appeal";
}