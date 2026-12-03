namespace NoMoreTears.Modules.Trust.Contracts.Responses;

/// <summary>
///     Public profile of a master (FR-TRS-12).
/// </summary>
public sealed record MasterProfileResponse(
    Guid MasterId,
    double Reputation,
    int VerifiedReviews,
    double? AverageRating,
    double CompletionRate,
    double NoShowRate,
    int CompletedRequests,
    DateTimeOffset? MemberSince,
    DateTimeOffset? CalculatedAt);