using FluentValidation;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetDistribution;

public sealed class GetDistributionQueryValidator : AbstractValidator<GetDistributionQuery>
{
    public GetDistributionQueryValidator()
    {
        RuleFor(query => query.DistributionId).RequiredId("Distribution id");
    }
}