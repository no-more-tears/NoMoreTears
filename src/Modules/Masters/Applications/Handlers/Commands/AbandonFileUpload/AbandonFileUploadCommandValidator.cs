using FluentValidation;
using NoMoreTears.Modules.Masters.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Masters.Applications.Handlers.Commands.AbandonFileUpload;

public sealed class AbandonFileUploadCommandValidator : AbstractValidator<AbandonFileUploadCommand>
{
    public AbandonFileUploadCommandValidator()
    {
        RuleFor(command => command.UploadId).RequiredId("Upload id");
    }
}