using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetOwnSanctions;

public sealed class GetOwnSanctionsQueryValidator : AbstractValidator<GetOwnSanctionsQuery>
{
    public GetOwnSanctionsQueryValidator()
    {
        RuleFor(query => query.UserId).RequiredId("User id");

        RuleFor(query => query.PageNumber).PageNumber();

        RuleFor(query => query.PageSize).PageSize();
    }
}