using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.LiftMeasure;

public sealed class LiftMeasureCommandValidator : AbstractValidator<LiftMeasureCommand>
{
    public LiftMeasureCommandValidator()
    {
        RuleFor(command => command.ReviewerId).RequiredId("Reviewer id");

        RuleFor(command => command.MeasureId).RequiredId("Measure id");

        RuleFor(command => command.Justification).Justification();
    }
}