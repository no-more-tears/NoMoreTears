namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetDistribution;

/// <summary>
///     Returns a distribution with all candidates and their scores for arbiters.
/// </summary>
public sealed record GetDistributionQuery(
    Guid DistributionId) : IQuery<DistributionResponse>;