namespace NoMoreTears.Modules.Trust.HostSide.Consumers.Consumers.Requests;

internal static class RequestsEventFilters
{
    private const string NoShow = nameof(NoShow);

    private const string MasterRefusal = nameof(MasterRefusal);

    private const string RefusedByMaster = nameof(RefusedByMaster);

    /// <summary>
    ///     Outcome of Trust for the failure kind of Requests, or null for an unknown kind.
    /// </summary>
    public static string? OutcomeOf(string failureKind) => failureKind switch
    {
        NoShow => NoShow,
        MasterRefusal => RefusedByMaster,
        _ => null
    };
}