using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.SubmitEvidence;

public sealed class SubmitEvidenceCommandValidator : AbstractValidator<SubmitEvidenceCommand>
{
    public SubmitEvidenceCommandValidator()
    {
        RuleFor(command => command.UserId).RequiredId("User id");

        RuleFor(command => command.IncidentId).RequiredId("Incident id");

        RuleFor(command => command.Statement).Statement();

        RuleFor(command => command.FileIds).FileIds();
    }
}