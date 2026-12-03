namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.ImposeSanction;

public sealed class ImposeSanctionCommandHandler(
    ISanctionService sanctionService,
    IEventPublisher<ITrustOutbox> eventPublisher) : ICommandHandler<ImposeSanctionCommand, SanctionResponse>
{
    public async Task<SanctionResponse> Handle(
        ImposeSanctionCommand request,
        CancellationToken cancellationToken)
    {
        var response = await sanctionService.ImposeAsync(request.ArbiterId, request.IncidentId, request.SubjectRole, request.Step, request.Justification, cancellationToken);

        await eventPublisher.PublishImposedAsync(response, cancellationToken);

        return response;
    }
}