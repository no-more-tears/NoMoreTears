using FluentValidation;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetPolicy;

public sealed class GetPolicyQueryValidator : AbstractValidator<GetPolicyQuery>
{
    public GetPolicyQueryValidator()
    {
        RuleFor(query => query.PolicyId).RequiredId("Policy id");
    }
}