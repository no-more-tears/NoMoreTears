namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetDispatchMaster;

/// <summary>
///     Returns the Dispatch view of a master for arbiters.
/// </summary>
public sealed record GetDispatchMasterQuery(
    Guid MasterId) : IQuery<MasterDispatchResponse>;