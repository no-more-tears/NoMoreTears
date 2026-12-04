using FluentValidation;
using NoMoreTears.Modules.Requests.Applications.Handlers.Validation;
using NoMoreTears.Modules.Requests.Domain.Enums;

namespace NoMoreTears.Modules.Requests.Applications.Handlers.Commands.DisputeRequest;

public sealed class DisputeRequestCommandValidator : AbstractValidator<DisputeRequestCommand>
{
    public DisputeRequestCommandValidator()
    {
        RuleFor(command => command.RequestId).RequiredId("Request id");

        RuleFor(command => command.IncidentId).RequiredId("Incident id");

        RuleFor(command => command.SubjectId).RequiredId("Subject id");

        RuleFor(command => command.SubjectRole)
            .Must(role => role is InitiatorRole.Client or InitiatorRole.Master)
            .WithMessage("Subject role must be Client or Master.");
    }
}