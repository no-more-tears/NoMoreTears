using FluentValidation;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.LiftMeasure;

public sealed class LiftMeasureCommandValidator : AbstractValidator<LiftMeasureCommand>
{
    public LiftMeasureCommandValidator()
    {
        RuleFor(command => command.MasterId).RequiredId("Master id");

        RuleFor(command => command.MeasureId).RequiredId("Measure id");
    }
}