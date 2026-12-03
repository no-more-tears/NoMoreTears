using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.LiftSanction;

public sealed class LiftSanctionCommandValidator : AbstractValidator<LiftSanctionCommand>
{
    public LiftSanctionCommandValidator()
    {
        RuleFor(command => command.ReviewerId).RequiredId("Reviewer id");

        RuleFor(command => command.SanctionId).RequiredId("Sanction id");

        RuleFor(command => command.Justification).Justification();
    }
}