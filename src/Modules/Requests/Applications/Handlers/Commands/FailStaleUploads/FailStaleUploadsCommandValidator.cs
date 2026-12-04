using FluentValidation;

namespace NoMoreTears.Modules.Requests.Applications.Handlers.Commands.FailStaleUploads;

public sealed class FailStaleUploadsCommandValidator : AbstractValidator<FailStaleUploadsCommand>
{
    public FailStaleUploadsCommandValidator()
    {
        RuleFor(command => command.MaxAge).GreaterThan(TimeSpan.Zero).WithMessage("Maximum age of an upload must be positive.");

        RuleFor(command => command.BatchSize).GreaterThan(0).WithMessage("Batch size must be greater than 0.");
    }
}
