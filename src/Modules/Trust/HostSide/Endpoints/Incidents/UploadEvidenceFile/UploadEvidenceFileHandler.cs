using NoMoreTears.Modules.Trust.Applications.Handlers.Commands.UploadEvidenceFile;

namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Incidents.UploadEvidenceFile;

public static class UploadEvidenceFileHandler
{
    public static async Task<IResult> Handle(
        IFormFile file,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        await using var content = file.OpenReadStream();

        var command = new UploadEvidenceFileCommand(currentUserSession.GetRequiredUserId(), content, file.ContentType, file.Length);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}