using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.SubmitAppeal;

public sealed class SubmitAppealCommandValidator : AbstractValidator<SubmitAppealCommand>
{
    public SubmitAppealCommandValidator()
    {
        RuleFor(command => command.UserId).RequiredId("User id");

        RuleFor(command => command.IncidentId).RequiredId("Incident id");

        RuleFor(command => command.Statement).Statement();
    }
}