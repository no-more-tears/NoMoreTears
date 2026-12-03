namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetMasterProfile;

/// <summary>
///     Public profile of a master (FR-TRS-12).
/// </summary>
public sealed record GetMasterProfileQuery(
    Guid MasterId) : IQuery<MasterProfileResponse>;