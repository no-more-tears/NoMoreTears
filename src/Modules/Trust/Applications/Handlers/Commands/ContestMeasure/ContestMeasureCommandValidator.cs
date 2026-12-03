using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.ContestMeasure;

public sealed class ContestMeasureCommandValidator : AbstractValidator<ContestMeasureCommand>
{
    public ContestMeasureCommandValidator()
    {
        RuleFor(command => command.UserId).RequiredId("User id");

        RuleFor(command => command.MeasureId).RequiredId("Measure id");

        RuleFor(command => command.Statement).Statement();
    }
}