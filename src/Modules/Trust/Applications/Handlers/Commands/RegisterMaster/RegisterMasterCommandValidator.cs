using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.RegisterMaster;

public sealed class RegisterMasterCommandValidator : AbstractValidator<RegisterMasterCommand>
{
    public RegisterMasterCommandValidator()
    {
        RuleFor(command => command.MasterId).RequiredId("Master id");
    }
}