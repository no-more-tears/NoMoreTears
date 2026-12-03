using FluentValidation;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.PlanDistribution;

public sealed class PlanDistributionCommandValidator : AbstractValidator<PlanDistributionCommand>
{
    public PlanDistributionCommandValidator()
    {
        RuleFor(command => command.RequestId).RequiredId("Request id");

        RuleFor(command => command.CategoryId).RequiredId("Category id");

        RuleFor(command => command.PublicationNumber).GreaterThan(0).WithMessage("Publication number must be greater than 0.");

        RuleFor(command => command.Latitude).Latitude();

        RuleFor(command => command.Longitude).Longitude();
    }
}