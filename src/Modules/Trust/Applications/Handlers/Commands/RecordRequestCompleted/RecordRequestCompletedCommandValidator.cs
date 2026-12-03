using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.RecordRequestCompleted;

public sealed class RecordRequestCompletedCommandValidator : AbstractValidator<RecordRequestCompletedCommand>
{
    public RecordRequestCompletedCommandValidator()
    {
        RuleFor(command => command.RequestId).RequiredId("Request id");

        RuleFor(command => command.ClientId).RequiredId("Client id");

        RuleFor(command => command.MasterId).RequiredId("Master id");
    }
}