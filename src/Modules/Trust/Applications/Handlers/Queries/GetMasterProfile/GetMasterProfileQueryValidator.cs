using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetMasterProfile;

public sealed class GetMasterProfileQueryValidator : AbstractValidator<GetMasterProfileQuery>
{
    public GetMasterProfileQueryValidator()
    {
        RuleFor(query => query.MasterId).RequiredId("Master id");
    }
}