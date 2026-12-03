using NoMoreTears.Modules.Trust.Contracts.Constants;

namespace NoMoreTears.Modules.Dispatch.HostSide.Consumers.Consumers.Trust;

/// <summary>
///     Selects the Trust decisions that affect distribution and translates them into measures (anti-corruption layer).
///     A suspension and a feed suspension reach Dispatch through the access of the master published by Masters.
/// </summary>
internal static class TrustEventFilters
{
    public const string Restriction = nameof(Restriction);

    private static readonly string[] DispatchEffects =
    [
        MeasureEffects.Cooldown,
        MeasureEffects.WaveOneExclusion,
        MeasureEffects.AcceptanceThrottle,
        MeasureEffects.StepUpVerification
    ];

    public static bool IsAboutMaster(string subjectRole) =>
        string.Equals(subjectRole, PartyRoles.Master, StringComparison.Ordinal);

    public static bool IsRestriction(string sanctionKind) =>
        string.Equals(sanctionKind, SanctionKinds.Restriction, StringComparison.Ordinal);

    /// <summary>
    ///     Effects of a temporary measure that Dispatch applies; the names of the effects are the names of the measures.
    /// </summary>
    public static IReadOnlyList<string> DispatchEffectsOf(IReadOnlyCollection<string> effects) =>
        [.. DispatchEffects.Where(effect => effects.Contains(effect, StringComparer.Ordinal))];
}