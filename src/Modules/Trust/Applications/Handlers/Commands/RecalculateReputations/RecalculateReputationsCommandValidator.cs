using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.RecalculateReputations;

public sealed class RecalculateReputationsCommandValidator : AbstractValidator<RecalculateReputationsCommand>
{
    public RecalculateReputationsCommandValidator()
    {
        RuleFor(command => command.BatchSize).BatchSize();
    }
}