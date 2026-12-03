using FluentValidation;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetPolicies;

public sealed class GetPoliciesQueryValidator : AbstractValidator<GetPoliciesQuery>
{
    public GetPoliciesQueryValidator()
    {
        RuleFor(query => query.PageNumber).PageNumber();

        RuleFor(query => query.PageSize).PageSize();
    }
}