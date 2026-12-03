using FluentValidation;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Validation;

/// <summary>
///     Shared validation rules of Dispatch requests. The domain enforces the business rules again;
///     validators only reject malformed input early with 400.
/// </summary>
internal static class DispatchValidationRules
{
    /// <summary>
    ///     Outcomes of an accepted request known to Dispatch.
    /// </summary>
    private static readonly string[] Outcomes = ["Completed", "NoShow", "RefusedByMaster", "CancelledByClient"];

    /// <summary>
    ///     Effects of Trust measures known to Dispatch.
    /// </summary>
    private static readonly string[] MeasureKinds = ["Restriction", "WaveOneExclusion", "Cooldown", "AcceptanceThrottle", "StepUpVerification"];

    public static IRuleBuilderOptions<T, Guid> RequiredId<T>(this IRuleBuilder<T, Guid> rule, string name) =>
        rule.NotEmpty().WithMessage($"{name} is required.");

    public static IRuleBuilderOptions<T, double> Latitude<T>(this IRuleBuilder<T, double> rule) =>
        rule.InclusiveBetween(-90, 90).WithMessage("Latitude must be between -90 and 90 degrees.");

    public static IRuleBuilderOptions<T, double> Longitude<T>(this IRuleBuilder<T, double> rule) =>
        rule.InclusiveBetween(-180, 180).WithMessage("Longitude must be between -180 and 180 degrees.");

    public static IRuleBuilderOptions<T, string> Outcome<T>(this IRuleBuilder<T, string> rule) =>
        rule
            .Must(outcome => Array.Exists(Outcomes, known => string.Equals(known, outcome, StringComparison.OrdinalIgnoreCase)))
            .WithMessage("Outcome '{PropertyValue}' is unknown.");

    public static IRuleBuilderOptions<T, IReadOnlyList<string>> MeasureKindsRule<T>(this IRuleBuilder<T, IReadOnlyList<string>> rule) =>
        rule
            .NotEmpty().WithMessage("Measure kinds are required.")
            .Must(kinds => kinds is null || kinds.All(kind => Array.Exists(MeasureKinds, known => string.Equals(known, kind, StringComparison.OrdinalIgnoreCase))))
            .WithMessage("Measure kinds contain an unknown kind.");

    public static IRuleBuilderOptions<T, int> BatchSize<T>(this IRuleBuilder<T, int> rule) =>
        rule.GreaterThan(0).WithMessage("Batch size must be greater than 0.");

    public static IRuleBuilderOptions<T, int> PageNumber<T>(this IRuleBuilder<T, int> rule) =>
        rule.GreaterThan(0).WithMessage("Page number must be greater than 0.");

    public static IRuleBuilderOptions<T, int> PageSize<T>(this IRuleBuilder<T, int> rule) =>
        rule
            .GreaterThan(0).WithMessage("Page size must be greater than 0.")
            .LessThanOrEqualTo(100).WithMessage("Page size must not exceed 100 items.");
}