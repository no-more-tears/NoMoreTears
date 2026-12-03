using FluentValidation;
using NoMoreTears.Modules.Trust.Domain;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

internal static class TrustValidationRules
{
    private static readonly string[] DecisionOutcomes = ["ViolationConfirmed", "ViolationNotConfirmed"];

    private static readonly string[] AppealOutcomes = ["DecisionUpheld", "DecisionOverturned"];

    private static readonly string[] PartyRoles = ["Client", "Master"];

    private static readonly string[] Failures = ["NoShow", "RefusedByMaster"];

    public static IRuleBuilderOptions<T, Guid> RequiredId<T>(this IRuleBuilder<T, Guid> rule, string name) =>
        rule.NotEmpty().WithMessage($"{name} is required.");

    public static IRuleBuilderOptions<T, int> Rating<T>(this IRuleBuilder<T, int> rule) =>
        rule
            .InclusiveBetween(TrustRules.MinRating, TrustRules.MaxRating)
            .WithMessage("Rating must be from 1 to 5, but was {PropertyValue}.");

    public static IRuleBuilderOptions<T, string?> Comment<T>(this IRuleBuilder<T, string?> rule) =>
        rule
            .MaximumLength(TrustRules.MaxReviewCommentLength)
            .WithMessage($"Review comment must contain from 1 to {TrustRules.MaxReviewCommentLength} characters.");

    public static IRuleBuilderOptions<T, string> Statement<T>(this IRuleBuilder<T, string> rule) =>
        rule
            .NotEmpty().WithMessage("Statement is required.")
            .MaximumLength(TrustRules.MaxStatementLength)
            .WithMessage($"Statement must contain from 1 to {TrustRules.MaxStatementLength} characters.");

    public static IRuleBuilderOptions<T, string> Justification<T>(this IRuleBuilder<T, string> rule) =>
        rule
            .NotEmpty().WithMessage("Justification is required.")
            .MaximumLength(TrustRules.MaxJustificationLength)
            .WithMessage($"Justification must contain from 1 to {TrustRules.MaxJustificationLength} characters.");

    public static IRuleBuilderOptions<T, IReadOnlyList<Guid>?> FileIds<T>(this IRuleBuilder<T, IReadOnlyList<Guid>?> rule) =>
        rule
            .Must(ids => ids is null || ids.Count <= TrustRules.MaxEvidenceFiles)
            .WithMessage($"Evidence can contain at most {TrustRules.MaxEvidenceFiles} files.")
            .Must(ids => ids is null || (ids.All(id => id != Guid.Empty) && ids.Distinct().Count() == ids.Count))
            .WithMessage("File ids must be distinct and not empty.");

    public static IRuleBuilderOptions<T, string> DecisionOutcome<T>(this IRuleBuilder<T, string> rule) =>
        rule.OneOf(DecisionOutcomes, "Decision outcome '{PropertyValue}' is unknown.");

    public static IRuleBuilderOptions<T, string> AppealOutcome<T>(this IRuleBuilder<T, string> rule) =>
        rule.OneOf(AppealOutcomes, "Appeal outcome '{PropertyValue}' is unknown.");

    public static IRuleBuilderOptions<T, string> PartyRole<T>(this IRuleBuilder<T, string> rule) =>
        rule.OneOf(PartyRoles, "Party role '{PropertyValue}' is unknown.");

    public static IRuleBuilderOptions<T, string> Failure<T>(this IRuleBuilder<T, string> rule) =>
        rule.OneOf(Failures, "Outcome '{PropertyValue}' is unknown.");

    public static IRuleBuilderOptions<T, int> SanctionStep<T>(this IRuleBuilder<T, int> rule) =>
        rule.InclusiveBetween(1, 4).WithMessage("Sanction step must be from 1 to 4.");

    public static IRuleBuilderOptions<T, int> BatchSize<T>(this IRuleBuilder<T, int> rule) =>
        rule.GreaterThan(0).WithMessage("Batch size must be greater than 0.");

    public static IRuleBuilderOptions<T, int> PageNumber<T>(this IRuleBuilder<T, int> rule) =>
        rule.GreaterThan(0).WithMessage("Page number must be greater than 0.");

    public static IRuleBuilderOptions<T, int> PageSize<T>(this IRuleBuilder<T, int> rule) =>
        rule
            .GreaterThan(0).WithMessage("Page size must be greater than 0.")
            .LessThanOrEqualTo(100).WithMessage("Page size must not exceed 100 items.");

    private static IRuleBuilderOptions<T, string> OneOf<T>(this IRuleBuilder<T, string> rule, string[] known, string message) =>
        rule
            .Must(value => Array.Exists(known, item => string.Equals(item, value, StringComparison.OrdinalIgnoreCase)))
            .WithMessage(message);
}