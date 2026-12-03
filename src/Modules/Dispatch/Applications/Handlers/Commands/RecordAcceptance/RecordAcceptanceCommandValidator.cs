using FluentValidation;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.RecordAcceptance;

public sealed class RecordAcceptanceCommandValidator : AbstractValidator<RecordAcceptanceCommand>
{
    public RecordAcceptanceCommandValidator()
    {
        RuleFor(command => command.RequestId).RequiredId("Request id");

        RuleFor(command => command.MasterId).RequiredId("Master id");
    }
}