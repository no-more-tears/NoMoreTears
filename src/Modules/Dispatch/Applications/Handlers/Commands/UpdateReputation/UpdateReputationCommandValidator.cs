using FluentValidation;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.UpdateReputation;

public sealed class UpdateReputationCommandValidator : AbstractValidator<UpdateReputationCommand>
{
    public UpdateReputationCommandValidator()
    {
        RuleFor(command => command.MasterId).RequiredId("Master id");

        RuleFor(command => command.Reputation).InclusiveBetween(0, 1).WithMessage("Reputation must be from 0 to 1.");
    }
}