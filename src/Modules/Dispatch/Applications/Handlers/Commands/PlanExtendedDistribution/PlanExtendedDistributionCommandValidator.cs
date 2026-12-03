using FluentValidation;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.PlanExtendedDistribution;

public sealed class PlanExtendedDistributionCommandValidator : AbstractValidator<PlanExtendedDistributionCommand>
{
    public PlanExtendedDistributionCommandValidator()
    {
        RuleFor(command => command.RequestId).RequiredId("Request id");
    }
}