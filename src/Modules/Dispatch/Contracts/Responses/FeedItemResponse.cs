namespace NoMoreTears.Modules.Dispatch.Contracts.Responses;

/// <summary>
///     Request in the feed of a master. The address is revealed by Requests only after acceptance.
/// </summary>
public sealed record FeedItemResponse(
    Guid RequestId,
    Guid DistributionId,
    Guid CategoryId,
    int PublicationNumber,
    bool IsRepublication,
    int Wave,
    DateTimeOffset OfferedAt,
    DateTimeOffset AcceptanceDeadline,
    ScoreResponse Score);