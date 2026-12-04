namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.SubmitComplaint;

public sealed class SubmitComplaintCommandHandler(
    IIncidentService incidentService,
    IReputationService reputationService,
    IEventPublisher<ITrustOutbox> eventPublisher) : ICommandHandler<SubmitComplaintCommand, IncidentResponse>
{
    public async Task<IncidentResponse> Handle(
        SubmitComplaintCommand request,
        CancellationToken cancellationToken)
    {
        var result = await incidentService.SubmitComplaintAsync(request.UserId, request.RequestId, request.SubjectId, request.Statement, request.FileIds, cancellationToken);

        await eventPublisher.PublishOpenedAsync(result.Incident, cancellationToken);
        await eventPublisher.PublishReputationOfAsync(reputationService, result.ReputationMasterId, cancellationToken);

        return result.Incident;
    }
}