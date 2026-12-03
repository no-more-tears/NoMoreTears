using NoMoreTears.Modules.Trust.Applications.Handlers.Commands.LeaveReview;

namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Reviews.LeaveReview;

public static class LeaveReviewHandler
{
    public static async Task<IResult> Handle(
        [FromBody] LeaveReviewRequest request,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new LeaveReviewCommand(currentUserSession.GetRequiredUserId(), request.RequestId, request.Rating, request.Comment);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}