namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.CreatePolicy;

public sealed class CreatePolicyCommandHandler(
    IPolicyService policyService,
    IEventPublisher<IDispatchOutbox> eventPublisher) : ICommandHandler<CreatePolicyCommand, DispatchPolicyResponse>
{
    public async Task<DispatchPolicyResponse> Handle(
        CreatePolicyCommand request,
        CancellationToken cancellationToken)
    {
        var response = await policyService.CreateAsync(request.Policy, cancellationToken);
        var createdAt = response.CreatedAt
            ?? throw new InvalidOperationException($"Dispatch policy {response.Id} has no creation time.");

        await eventPublisher.PublishAsync(
            new DispatchPolicyCreatedEvent(response.Id, request.CreatedBy, response.EffectiveFrom, createdAt),
            cancellationToken);

        return response;
    }
}