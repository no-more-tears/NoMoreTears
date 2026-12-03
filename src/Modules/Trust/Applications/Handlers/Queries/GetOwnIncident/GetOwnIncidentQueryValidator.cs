using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetOwnIncident;

public sealed class GetOwnIncidentQueryValidator : AbstractValidator<GetOwnIncidentQuery>
{
    public GetOwnIncidentQueryValidator()
    {
        RuleFor(query => query.UserId).RequiredId("User id");

        RuleFor(query => query.IncidentId).RequiredId("Incident id");
    }
}