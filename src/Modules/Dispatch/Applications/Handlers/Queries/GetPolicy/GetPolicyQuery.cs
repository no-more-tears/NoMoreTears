namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetPolicy;

/// <summary>
///     Returns a version of the dispatch parameters.
/// </summary>
public sealed record GetPolicyQuery(
    Guid PolicyId) : IQuery<DispatchPolicyResponse>;