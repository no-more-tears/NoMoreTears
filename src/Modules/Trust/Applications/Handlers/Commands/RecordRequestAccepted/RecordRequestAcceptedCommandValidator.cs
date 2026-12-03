using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.RecordRequestAccepted;

public sealed class RecordRequestAcceptedCommandValidator : AbstractValidator<RecordRequestAcceptedCommand>
{
    public RecordRequestAcceptedCommandValidator()
    {
        RuleFor(command => command.RequestId).RequiredId("Request id");

        RuleFor(command => command.ClientId).RequiredId("Client id");

        RuleFor(command => command.MasterId).RequiredId("Master id");
    }
}