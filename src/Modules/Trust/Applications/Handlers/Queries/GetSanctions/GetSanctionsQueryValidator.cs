using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetSanctions;

public sealed class GetSanctionsQueryValidator : AbstractValidator<GetSanctionsQuery>
{
    public GetSanctionsQueryValidator()
    {
        RuleFor(query => query.PageNumber).PageNumber();

        RuleFor(query => query.PageSize).PageSize();
    }
}