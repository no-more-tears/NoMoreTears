namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.SubmitAppeal;

public sealed class SubmitAppealCommandHandler(
    IIncidentService incidentService) : ICommandHandler<SubmitAppealCommand, IncidentResponse>
{
    public async Task<IncidentResponse> Handle(
        SubmitAppealCommand request,
        CancellationToken cancellationToken)
    {
        return await incidentService.SubmitAppealAsync(request.UserId, request.IncidentId, request.Statement, cancellationToken);
    }
}