using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.RecordAutomationSuspected;

public sealed class RecordAutomationSuspectedCommandValidator : AbstractValidator<RecordAutomationSuspectedCommand>
{
    public RecordAutomationSuspectedCommandValidator()
    {
        RuleFor(command => command.MasterId).RequiredId("Master id");

        RuleFor(command => command.RequestId).RequiredId("Request id");
    }
}