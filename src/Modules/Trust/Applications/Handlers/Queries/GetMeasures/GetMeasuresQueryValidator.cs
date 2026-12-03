using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetMeasures;

public sealed class GetMeasuresQueryValidator : AbstractValidator<GetMeasuresQuery>
{
    public GetMeasuresQueryValidator()
    {
        RuleFor(query => query.PageNumber).PageNumber();

        RuleFor(query => query.PageSize).PageSize();
    }
}