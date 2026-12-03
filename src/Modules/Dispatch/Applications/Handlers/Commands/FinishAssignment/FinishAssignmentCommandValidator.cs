using FluentValidation;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.FinishAssignment;

public sealed class FinishAssignmentCommandValidator : AbstractValidator<FinishAssignmentCommand>
{
    public FinishAssignmentCommandValidator()
    {
        RuleFor(command => command.MasterId).RequiredId("Master id");

        RuleFor(command => command.RequestId).RequiredId("Request id");

        RuleFor(command => command.Outcome).Outcome();
    }
}