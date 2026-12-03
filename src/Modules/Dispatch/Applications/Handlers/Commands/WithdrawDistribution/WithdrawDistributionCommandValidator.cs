using FluentValidation;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.WithdrawDistribution;

public sealed class WithdrawDistributionCommandValidator : AbstractValidator<WithdrawDistributionCommand>
{
    public WithdrawDistributionCommandValidator()
    {
        RuleFor(command => command.RequestId).RequiredId("Request id");
    }
}