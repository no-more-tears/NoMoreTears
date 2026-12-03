namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetCurrentPolicy;

/// <summary>
///     Returns the version of the dispatch parameters in effect now.
/// </summary>
public sealed record GetCurrentPolicyQuery : IQuery<DispatchPolicyResponse>;