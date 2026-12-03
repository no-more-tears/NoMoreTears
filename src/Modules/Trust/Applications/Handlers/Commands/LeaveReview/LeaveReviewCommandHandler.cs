namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.LeaveReview;

public sealed class LeaveReviewCommandHandler(
    IReviewService reviewService,
    IReputationService reputationService,
    IEventPublisher<ITrustOutbox> eventPublisher) : ICommandHandler<LeaveReviewCommand, ReviewResponse>
{
    public async Task<ReviewResponse> Handle(
        LeaveReviewCommand request,
        CancellationToken cancellationToken)
    {
        var response = await reviewService.LeaveAsync(request.ClientId, request.RequestId, request.Rating, request.Comment, cancellationToken);
        await eventPublisher.PublishReputationOfAsync(reputationService, response.MasterId, cancellationToken);

        return response;
    }
}