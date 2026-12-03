namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetFeed;

public sealed class GetFeedQueryHandler(
    IFeedService feedService) : IQueryHandler<GetFeedQuery, FeedResponse>
{
    public async Task<FeedResponse> Handle(
        GetFeedQuery request,
        CancellationToken cancellationToken)
    {
        return await feedService.GetFeedAsync(request.MasterId, cancellationToken);
    }
}