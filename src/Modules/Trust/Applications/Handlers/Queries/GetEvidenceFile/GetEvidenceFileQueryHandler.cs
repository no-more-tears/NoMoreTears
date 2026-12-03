namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetEvidenceFile;

public sealed class GetEvidenceFileQueryHandler(
    IIncidentService incidentService) : IQueryHandler<GetEvidenceFileQuery, FileContentResponse>
{
    public async Task<FileContentResponse> Handle(
        GetEvidenceFileQuery request,
        CancellationToken cancellationToken)
    {
        return await incidentService.GetEvidenceFileAsync(request.IncidentId, request.EvidenceId, request.FileIndex, cancellationToken);
    }
}