using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.RecordRequestFailed;

public sealed class RecordRequestFailedCommandValidator : AbstractValidator<RecordRequestFailedCommand>
{
    public RecordRequestFailedCommandValidator()
    {
        RuleFor(command => command.RequestId).RequiredId("Request id");

        RuleFor(command => command.ClientId).RequiredId("Client id");

        RuleFor(command => command.MasterId).RequiredId("Master id");

        RuleFor(command => command.Outcome).Failure();
    }
}