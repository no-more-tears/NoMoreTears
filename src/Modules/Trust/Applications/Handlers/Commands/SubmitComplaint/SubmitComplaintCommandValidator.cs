using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.SubmitComplaint;

public sealed class SubmitComplaintCommandValidator : AbstractValidator<SubmitComplaintCommand>
{
    public SubmitComplaintCommandValidator()
    {
        RuleFor(command => command.UserId).RequiredId("User id");

        RuleFor(command => command.RequestId).RequiredId("Request id");

        RuleFor(command => command.SubjectId)
            .Must((command, subjectId) => subjectId is null || (subjectId != Guid.Empty && subjectId != command.UserId))
            .WithMessage("Subject id must name another participant of the request.");

        RuleFor(command => command.Statement).Statement();

        RuleFor(command => command.FileIds).FileIds();
    }
}