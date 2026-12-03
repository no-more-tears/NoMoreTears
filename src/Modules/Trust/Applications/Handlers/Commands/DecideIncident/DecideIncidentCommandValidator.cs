using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.DecideIncident;

public sealed class DecideIncidentCommandValidator : AbstractValidator<DecideIncidentCommand>
{
    public DecideIncidentCommandValidator()
    {
        RuleFor(command => command.ArbiterId).RequiredId("Arbiter id");

        RuleFor(command => command.IncidentId).RequiredId("Incident id");

        RuleFor(command => command.Outcome).DecisionOutcome();

        RuleFor(command => command.Justification).Justification();
    }
}