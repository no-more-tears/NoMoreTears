using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.ImposeSanction;

public sealed class ImposeSanctionCommandValidator : AbstractValidator<ImposeSanctionCommand>
{
    public ImposeSanctionCommandValidator()
    {
        RuleFor(command => command.ArbiterId).RequiredId("Arbiter id");

        RuleFor(command => command.IncidentId).RequiredId("Incident id");

        RuleFor(command => command.SubjectRole).PartyRole();

        RuleFor(command => command.Step).SanctionStep();

        RuleFor(command => command.Justification).Justification();
    }
}