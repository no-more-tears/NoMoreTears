using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.DecideAppeal;

public sealed class DecideAppealCommandValidator : AbstractValidator<DecideAppealCommand>
{
    public DecideAppealCommandValidator()
    {
        RuleFor(command => command.AdministratorId).RequiredId("Administrator id");

        RuleFor(command => command.IncidentId).RequiredId("Incident id");

        RuleFor(command => command.Outcome).AppealOutcome();

        RuleFor(command => command.Justification).Justification();
    }
}