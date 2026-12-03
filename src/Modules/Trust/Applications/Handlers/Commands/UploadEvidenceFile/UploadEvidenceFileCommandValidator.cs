using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.UploadEvidenceFile;

public sealed class UploadEvidenceFileCommandValidator : AbstractValidator<UploadEvidenceFileCommand>
{
    public UploadEvidenceFileCommandValidator()
    {
        RuleFor(command => command.UserId).RequiredId("User id");

        RuleFor(command => command.Content).NotNull().WithMessage("File is required.");

        RuleFor(command => command.ContentType).NotEmpty().WithMessage("Content type is required.");

        RuleFor(command => command.SizeInBytes).GreaterThan(0).WithMessage("File must not be empty.");
    }
}