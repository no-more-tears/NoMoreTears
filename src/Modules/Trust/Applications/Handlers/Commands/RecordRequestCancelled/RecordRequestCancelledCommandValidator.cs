using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.RecordRequestCancelled;

public sealed class RecordRequestCancelledCommandValidator : AbstractValidator<RecordRequestCancelledCommand>
{
    public RecordRequestCancelledCommandValidator()
    {
        RuleFor(command => command.RequestId).RequiredId("Request id");

        RuleFor(command => command.ClientId).RequiredId("Client id");

        RuleFor(command => command.MasterId).RequiredId("Master id");
    }
}