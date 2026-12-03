namespace NoMoreTears.Modules.Dispatch.Contracts.Requests;

/// <summary>
///     New version of the dispatch parameters (FR-DSP-02, FR-DSP-03). Without <see cref="EffectiveFrom"/>
///     the version takes effect immediately.
/// </summary>
public sealed record CreatePolicyRequest(
    ScoringWeightsRequest Weights,
    double RepublicationBonus,
    double RestrictionPenalty,
    IReadOnlyList<WaveRequest> Waves,
    NewcomerQuotaRequest NewcomerQuota,
    MasterLimitsRequest Limits,
    DateTimeOffset? EffectiveFrom);