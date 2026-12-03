namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Support;

public static class Routes
{
    public const string Base = "/trust/support";

    public const string Incidents = $"{Base}/incidents";

    public const string Incident = $"{Incidents}/{{incidentId:guid}}";

    public const string Take = $"{Incident}/take";

    public const string Decision = $"{Incident}/decision";

    public const string AppealDecision = $"{Incident}/appeal-decision";

    public const string IncidentSanctions = $"{Incident}/sanctions";

    public const string EvidenceFile = $"{Incident}/evidence/{{evidenceId:guid}}/files/{{fileIndex:int}}";

    public const string Sanctions = $"{Base}/sanctions";

    public const string LiftSanction = $"{Sanctions}/{{sanctionId:guid}}/lift";

    public const string Measures = $"{Base}/measures";

    public const string Measure = $"{Measures}/{{measureId:guid}}";

    public const string ConfirmMeasure = $"{Measure}/confirm";

    public const string LiftMeasure = $"{Measure}/lift";
}