using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetMeasure;

public sealed class GetMeasureQueryValidator : AbstractValidator<GetMeasureQuery>
{
    public GetMeasureQueryValidator()
    {
        RuleFor(query => query.MeasureId).RequiredId("Measure id");
    }
}