using FluentValidation;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetFeed;

public sealed class GetFeedQueryValidator : AbstractValidator<GetFeedQuery>
{
    public GetFeedQueryValidator()
    {
        RuleFor(query => query.MasterId).RequiredId("Master id");
    }
}