using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.TakeIncident;

public sealed class TakeIncidentCommandValidator : AbstractValidator<TakeIncidentCommand>
{
    public TakeIncidentCommandValidator()
    {
        RuleFor(command => command.ArbiterId).RequiredId("Arbiter id");

        RuleFor(command => command.IncidentId).RequiredId("Incident id");
    }
}