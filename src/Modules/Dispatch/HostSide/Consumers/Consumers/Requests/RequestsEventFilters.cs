namespace NoMoreTears.Modules.Dispatch.HostSide.Consumers.Consumers.Requests;

/// <summary>
///     Translates the outcomes of requests published by Requests into the terms of Dispatch (anti-corruption layer).
/// </summary>
internal static class RequestsEventFilters
{
    public const string Completed = nameof(Completed);

    public const string CancelledByClient = nameof(CancelledByClient);

    private const string NoShow = nameof(NoShow);

    private const string MasterRefusal = nameof(MasterRefusal);

    private const string RefusedByMaster = nameof(RefusedByMaster);

    /// <summary>
    ///     Outcome of a failed request: a no-show or a refusal of the master; unknown kinds are ignored.
    /// </summary>
    public static string? OutcomeOf(string failureKind) => failureKind switch
    {
        NoShow => NoShow,
        MasterRefusal => RefusedByMaster,
        _ => null
    };
}