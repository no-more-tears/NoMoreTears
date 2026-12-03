using NoMoreTears.Modules.Trust.Domain;

namespace NoMoreTears.Modules.Trust.Infrastructures.DataAccess.DbContexts.Configurations;

internal static class ColumnLengths
{
    public const int Enum = 32;

    public const int ContentType = 128;

    public const int ReviewComment = TrustRules.MaxReviewCommentLength;

    public const int Statement = TrustRules.MaxStatementLength;

    public const int Justification = TrustRules.MaxJustificationLength;

    public const int Explanation = TrustRules.MaxExplanationLength;

    public const int StorageKey = TrustRules.MaxStorageKeyLength;
}