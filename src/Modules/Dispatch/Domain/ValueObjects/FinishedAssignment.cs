using NoMoreTears.Modules.Dispatch.Domain.Enums;

namespace NoMoreTears.Modules.Dispatch.Domain.ValueObjects;

/// <summary>
///     Request that the master accepted and that has ended; kept for the reliability and fairness factors.
/// </summary>
public sealed record FinishedAssignment
{
    /// <summary>
    ///     Identifier of the request.
    /// </summary>
    public Guid RequestId { get; }

    /// <summary>
    ///     Moment of acceptance.
    /// </summary>
    public DateTimeOffset AcceptedAt { get; }

    /// <summary>
    ///     How the request ended.
    /// </summary>
    public AssignmentOutcome Outcome { get; }

    /// <summary>
    ///     Moment the request ended.
    /// </summary>
    public DateTimeOffset FinishedAt { get; }

    /// <summary>
    ///     Whether the outcome is counted in the reliability of the master; a cancellation by the client is not.
    /// </summary>
    public bool CountsForReliability => Outcome is not AssignmentOutcome.CancelledByClient;

    private FinishedAssignment(
        Guid requestId,
        DateTimeOffset acceptedAt,
        AssignmentOutcome outcome,
        DateTimeOffset finishedAt)
    {
        RequestId = requestId;
        AcceptedAt = acceptedAt;
        Outcome = outcome;
        FinishedAt = finishedAt;
    }

    /// <summary>
    ///     Creates a finished assignment from an active one.
    /// </summary>
    public static FinishedAssignment Of(
        ActiveAssignment assignment,
        AssignmentOutcome outcome,
        DateTimeOffset finishedAt)
    {
        ArgumentNullException.ThrowIfNull(assignment);

        if (!Enum.IsDefined(outcome))
        {
            throw new ArgumentOutOfRangeException(nameof(outcome), outcome, "Outcome is unknown.");
        }

        return new FinishedAssignment(
            assignment.RequestId,
            assignment.AcceptedAt,
            outcome,
            finishedAt > assignment.AcceptedAt ? finishedAt : assignment.AcceptedAt);
    }

    /// <summary>
    ///     Creates a finished assignment of a request whose acceptance Dispatch has not seen yet.
    ///     The acceptance moment is <see cref="UnknownAcceptedAt"/>, so the request neither counts as a recent
    ///     acceptance for fair load nor as an acceptance of a later publication.
    /// </summary>
    public static FinishedAssignment WithoutAcceptance(
        Guid requestId,
        AssignmentOutcome outcome,
        DateTimeOffset finishedAt)
    {
        if (!Enum.IsDefined(outcome))
        {
            throw new ArgumentOutOfRangeException(nameof(outcome), outcome, "Outcome is unknown.");
        }

        return new FinishedAssignment(requestId, UnknownAcceptedAt, outcome, finishedAt);
    }

    /// <summary>
    ///     Acceptance moment of a request finished before Dispatch saw its acceptance.
    /// </summary>
    public static DateTimeOffset UnknownAcceptedAt { get; } = DateTimeOffset.UnixEpoch;
}