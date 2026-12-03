using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.LeaveReview;

public sealed class LeaveReviewCommandValidator : AbstractValidator<LeaveReviewCommand>
{
    public LeaveReviewCommandValidator()
    {
        RuleFor(command => command.ClientId).RequiredId("Client id");

        RuleFor(command => command.RequestId).RequiredId("Request id");

        RuleFor(command => command.Rating).Rating();

        RuleFor(command => command.Comment).Comment();
    }
}