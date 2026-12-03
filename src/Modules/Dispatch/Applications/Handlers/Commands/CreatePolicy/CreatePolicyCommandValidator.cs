using FluentValidation;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.CreatePolicy;

public sealed class CreatePolicyCommandValidator : AbstractValidator<CreatePolicyCommand>
{
    public CreatePolicyCommandValidator()
    {
        RuleFor(command => command.CreatedBy).RequiredId("Administrator id");

        RuleFor(command => command.Policy).NotNull().WithMessage("Dispatch policy is required.");

        When(command => command.Policy is not null, () =>
        {
            RuleFor(command => command.Policy.Weights).NotNull().WithMessage("Scoring weights are required.");

            RuleFor(command => command.Policy.Waves).NotEmpty().WithMessage("Waves are required.");

            RuleForEach(command => command.Policy.Waves).NotNull().WithMessage("Waves are required.");

            RuleFor(command => command.Policy.NewcomerQuota).NotNull().WithMessage("Newcomer quota is required.");

            RuleFor(command => command.Policy.Limits).NotNull().WithMessage("Master limits are required.");
        });
    }
}