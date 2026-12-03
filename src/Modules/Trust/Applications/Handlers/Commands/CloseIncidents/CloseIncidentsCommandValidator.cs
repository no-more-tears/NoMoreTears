using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.CloseIncidents;

public sealed class CloseIncidentsCommandValidator : AbstractValidator<CloseIncidentsCommand>
{
    public CloseIncidentsCommandValidator()
    {
        RuleFor(command => command.BatchSize).BatchSize();
    }
}