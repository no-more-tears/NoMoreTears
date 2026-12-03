using FluentValidation;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetFeedItem;

public sealed class GetFeedItemQueryValidator : AbstractValidator<GetFeedItemQuery>
{
    public GetFeedItemQueryValidator()
    {
        RuleFor(query => query.MasterId).RequiredId("Master id");

        RuleFor(query => query.RequestId).RequiredId("Request id");
    }
}