using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.DeleteExpiredUploads;

public sealed class DeleteExpiredUploadsCommandValidator : AbstractValidator<DeleteExpiredUploadsCommand>
{
    public DeleteExpiredUploadsCommandValidator()
    {
        RuleFor(command => command.BatchSize).BatchSize();
    }
}
