namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetFeedItem;

public sealed class GetFeedItemQueryHandler(
    IFeedService feedService) : IQueryHandler<GetFeedItemQuery, FeedItemResponse>
{
    public async Task<FeedItemResponse> Handle(
        GetFeedItemQuery request,
        CancellationToken cancellationToken)
    {
        return await feedService.GetItemAsync(request.MasterId, request.RequestId, cancellationToken);
    }
}