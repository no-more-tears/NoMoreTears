using NoMoreTears.Modules.Trust.Applications.Handlers.Commands.SubmitComplaint;

namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Incidents.SubmitComplaint;

public static class SubmitComplaintHandler
{
    public static async Task<IResult> Handle(
        [FromBody] SubmitComplaintRequest request,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new SubmitComplaintCommand(currentUserSession.GetRequiredUserId(), request.RequestId, request.SubjectId, request.Statement, request.FileIds);

        var response = await sender.Send(command, cancellationToken);

        return Results.CreatedAtRoute(EndpointName.GetOwnIncident, new { incidentId = response.Id }, response);
    }
}