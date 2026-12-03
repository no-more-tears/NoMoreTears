using FluentValidation;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.SaveFeedAccess;

public sealed class SaveFeedAccessCommandValidator : AbstractValidator<SaveFeedAccessCommand>
{
    public SaveFeedAccessCommandValidator()
    {
        RuleFor(command => command.MasterId).RequiredId("Master id");

        RuleFor(command => command.CategoryIds).NotNull().WithMessage("Categories are required.");

        RuleFor(command => command.ServiceArea).NotNull().WithMessage("Service area is required.");

        RuleFor(command => command.WorkSchedule).NotNull().WithMessage("Work schedule is required.");
    }
}