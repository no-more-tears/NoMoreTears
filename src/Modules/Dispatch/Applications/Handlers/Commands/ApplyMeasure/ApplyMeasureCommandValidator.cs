using FluentValidation;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.ApplyMeasure;

public sealed class ApplyMeasureCommandValidator : AbstractValidator<ApplyMeasureCommand>
{
    public ApplyMeasureCommandValidator()
    {
        RuleFor(command => command.MasterId).RequiredId("Master id");

        RuleFor(command => command.MeasureId).RequiredId("Measure id");

        RuleFor(command => command.Kinds).MeasureKindsRule();
    }
}