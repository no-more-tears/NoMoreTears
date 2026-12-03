using NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetEvidenceFile;

namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Support.GetEvidenceFile;

public static class GetEvidenceFileHandler
{
    public static async Task<IResult> Handle(
        [FromRoute] Guid incidentId,
        [FromRoute] Guid evidenceId,
        [FromRoute] int fileIndex,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetEvidenceFileQuery(incidentId, evidenceId, fileIndex);

        var response = await sender.Send(query, cancellationToken);

        return Results.Stream(response.Content, response.ContentType, response.FileName);
    }
}