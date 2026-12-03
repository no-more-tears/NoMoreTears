using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.ConfirmMeasure;

public sealed class ConfirmMeasureCommandValidator : AbstractValidator<ConfirmMeasureCommand>
{
    public ConfirmMeasureCommandValidator()
    {
        RuleFor(command => command.ReviewerId).RequiredId("Reviewer id");

        RuleFor(command => command.MeasureId).RequiredId("Measure id");

        RuleFor(command => command.Justification).Justification();
    }
}