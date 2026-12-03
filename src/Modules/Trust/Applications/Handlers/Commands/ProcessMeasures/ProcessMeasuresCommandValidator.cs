using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.ProcessMeasures;

public sealed class ProcessMeasuresCommandValidator : AbstractValidator<ProcessMeasuresCommand>
{
    public ProcessMeasuresCommandValidator()
    {
        RuleFor(command => command.BatchSize).BatchSize();
    }
}