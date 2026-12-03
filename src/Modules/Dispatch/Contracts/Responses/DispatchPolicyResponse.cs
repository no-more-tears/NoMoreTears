namespace NoMoreTears.Modules.Dispatch.Contracts.Responses;

/// <summary>
///     Immutable version of the dispatch parameters; all versions form the audit trail of changes.
/// </summary>
public sealed record DispatchPolicyResponse(
    Guid Id,
    ScoringWeightsResponse Weights,
    double RepublicationBonus,
    double RestrictionPenalty,
    IReadOnlyList<WaveResponse> Waves,
    NewcomerQuotaResponse NewcomerQuota,
    MasterLimitsResponse Limits,
    DateTimeOffset EffectiveFrom,
    DateTimeOffset? CreatedAt);