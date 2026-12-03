using NoMoreTears.Modules.Dispatch.Applications.Handlers.Authorization;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetOwnDispatchProfile;

/// <summary>
///     Returns the Dispatch view of the current master: feed status, indicators, load and measures.
/// </summary>
public sealed record GetOwnDispatchProfileQuery(
    Guid MasterId) : IQuery<MasterDispatchResponse>, IDispatchMasterRequest;