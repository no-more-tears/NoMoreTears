using FluentValidation;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetOwnDispatchProfile;

public sealed class GetOwnDispatchProfileQueryValidator : AbstractValidator<GetOwnDispatchProfileQuery>
{
    public GetOwnDispatchProfileQueryValidator()
    {
        RuleFor(query => query.MasterId).RequiredId("Master id");
    }
}