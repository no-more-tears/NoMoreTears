using FluentValidation;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetDispatchMaster;

public sealed class GetDispatchMasterQueryValidator : AbstractValidator<GetDispatchMasterQuery>
{
    public GetDispatchMasterQueryValidator()
    {
        RuleFor(query => query.MasterId).RequiredId("Master id");
    }
}