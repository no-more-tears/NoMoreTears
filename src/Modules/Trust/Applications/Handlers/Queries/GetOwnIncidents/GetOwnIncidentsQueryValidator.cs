using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetOwnIncidents;

public sealed class GetOwnIncidentsQueryValidator : AbstractValidator<GetOwnIncidentsQuery>
{
    public GetOwnIncidentsQueryValidator()
    {
        RuleFor(query => query.UserId).RequiredId("User id");

        RuleFor(query => query.PageNumber).PageNumber();

        RuleFor(query => query.PageSize).PageSize();
    }
}