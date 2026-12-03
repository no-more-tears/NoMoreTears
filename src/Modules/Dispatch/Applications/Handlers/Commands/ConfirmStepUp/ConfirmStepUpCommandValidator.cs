using FluentValidation;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.ConfirmStepUp;

public sealed class ConfirmStepUpCommandValidator : AbstractValidator<ConfirmStepUpCommand>
{
    public ConfirmStepUpCommandValidator()
    {
        RuleFor(command => command.MasterId).RequiredId("Master id");

        RuleFor(command => command.ConfirmedBy).RequiredId("Arbiter id");
    }
}