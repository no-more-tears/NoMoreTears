using FluentValidation;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.AdvanceWaves;

public sealed class AdvanceWavesCommandValidator : AbstractValidator<AdvanceWavesCommand>
{
    public AdvanceWavesCommandValidator()
    {
        RuleFor(command => command.BatchSize).BatchSize();
    }
}