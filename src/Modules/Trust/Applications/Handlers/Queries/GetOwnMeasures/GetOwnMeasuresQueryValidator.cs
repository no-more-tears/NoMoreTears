using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetOwnMeasures;

public sealed class GetOwnMeasuresQueryValidator : AbstractValidator<GetOwnMeasuresQuery>
{
    public GetOwnMeasuresQueryValidator()
    {
        RuleFor(query => query.UserId).RequiredId("User id");

        RuleFor(query => query.PageNumber).PageNumber();

        RuleFor(query => query.PageSize).PageSize();
    }
}