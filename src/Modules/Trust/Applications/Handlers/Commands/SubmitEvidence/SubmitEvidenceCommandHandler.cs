namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.SubmitEvidence;

public sealed class SubmitEvidenceCommandHandler(
    IIncidentService incidentService) : ICommandHandler<SubmitEvidenceCommand, IncidentResponse>
{
    public async Task<IncidentResponse> Handle(
        SubmitEvidenceCommand request,
        CancellationToken cancellationToken)
    {
        return await incidentService.SubmitEvidenceAsync(request.UserId, request.IncidentId, request.Statement, request.FileIds, cancellationToken);
    }
}