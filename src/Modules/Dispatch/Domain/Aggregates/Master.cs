using NoMoreTears.Modules.Dispatch.Domain.Entities;
using NoMoreTears.Modules.Dispatch.Domain.Enums;
using NoMoreTears.Modules.Dispatch.Domain.Exceptions;
using NoMoreTears.Modules.Dispatch.Domain.ValueObjects;
using NoMoreTears.Shared.Domain;

namespace NoMoreTears.Modules.Dispatch.Domain.Aggregates;

/// <summary>
///     Master as seen by Dispatch. The identifier is the master id (the Identity user id).
/// </summary>
public sealed class Master : AuditableEntity<Guid>
{
    private List<Guid> _categoryIds = [];

    /// <summary>
    ///     Categories the master may receive, from the latest feed access snapshot of Masters.
    /// </summary>
    public IReadOnlyCollection<Guid> CategoryIds => _categoryIds.AsReadOnly();

    /// <summary>
    ///     Zone served by the master.
    /// </summary>
    public ServiceArea? ServiceArea { get; private set; }

    /// <summary>
    ///     Working hours of the master.
    /// </summary>
    public WorkSchedule? WorkSchedule { get; private set; }

    /// <summary>
    ///     Availability switch of the master.
    /// </summary>
    public bool IsAvailable { get; private set; }

    /// <summary>
    ///     End of an active suspension in Masters; <see cref="DateTimeOffset.MaxValue"/> means until it is lifted.
    /// </summary>
    public DateTimeOffset? SuspendedUntil { get; private set; }

    /// <summary>
    ///     Moment of the Masters state the feed access reflects; older states are ignored.
    /// </summary>
    public DateTimeOffset? AccessSnapshotAt { get; private set; }

    /// <summary>
    ///     Reputation from Trust, from 0 to 1.
    /// </summary>
    public double Reputation { get; private set; }

    /// <summary>
    ///     Moment Trust calculated the reputation; older calculations are ignored.
    /// </summary>
    public DateTimeOffset? ReputationCalculatedAt { get; private set; }

    /// <summary>
    ///     Total number of requests the master completed.
    /// </summary>
    public int CompletedRequests { get; private set; }

    /// <summary>
    ///     End of the cooldown after a refusal by the master.
    /// </summary>
    public DateTimeOffset? CooldownUntil { get; private set; }

    /// <summary>
    ///     Moment of the latest acceptance.
    /// </summary>
    public DateTimeOffset? LastAcceptedAt { get; private set; }

    /// <summary>
    ///     Whether the master must pass the step-up verification because automation was suspected.
    /// </summary>
    public bool IsStepUpRequired { get; private set; }

    /// <summary>
    ///     Moment automation was last suspected.
    /// </summary>
    public DateTimeOffset? AutomationSuspectedAt { get; private set; }

    private readonly List<ActiveAssignment> _activeAssignments = [];

    /// <summary>
    ///     Requests accepted and not finished yet.
    /// </summary>
    public IReadOnlyCollection<ActiveAssignment> ActiveAssignments => _activeAssignments.AsReadOnly();

    private readonly List<FinishedAssignment> _finishedAssignments = [];

    /// <summary>
    ///     Requests finished within the reliability period.
    /// </summary>
    public IReadOnlyCollection<FinishedAssignment> FinishedAssignments => _finishedAssignments.AsReadOnly();

    private readonly List<AcceptanceAttempt> _acceptanceAttempts = [];

    /// <summary>
    ///     Latest acceptances with their reaction times, kept to detect automation.
    /// </summary>
    public IReadOnlyCollection<AcceptanceAttempt> AcceptanceAttempts => _acceptanceAttempts.AsReadOnly();

    private readonly List<Measure> _measures = [];

    /// <summary>
    ///     Measures applied by Trust.
    /// </summary>
    public IReadOnlyCollection<Measure> Measures => _measures.AsReadOnly();

    private Master()
    {
    }

    private Master(Guid id)
    {
        Id = id;
    }

    /// <summary>
    ///     Creates the Dispatch view of a master, usually when Masters publishes the feed access.
    /// </summary>
    public static Master Create(
        Guid masterId,
        DateTimeOffset createdAt)
    {
        if (masterId == Guid.Empty)
        {
            throw new InvalidIdentifierException(nameof(masterId));
        }

        var master = new Master(masterId);
        master.MarkAsCreated(createdAt);

        return master;
    }

    /// <summary>
    ///     Replaces the feed access with a newer state of Masters; returns <c>false</c> when the given state is older.
    /// </summary>
    public bool RefreshAccess(
        FeedAccess access,
        DateTimeOffset snapshotAt)
    {
        ArgumentNullException.ThrowIfNull(access);

        if (snapshotAt < AccessSnapshotAt)
        {
            return false;
        }

        _categoryIds = [.. access.CategoryIds];
        ServiceArea = access.ServiceArea;
        WorkSchedule = access.WorkSchedule;
        IsAvailable = access.IsAvailable;
        SuspendedUntil = access.SuspendedUntil;
        AccessSnapshotAt = snapshotAt;
        MarkAsUpdated(snapshotAt);

        return true;
    }

    /// <summary>
    ///     Replaces the reputation with a newer calculation of Trust; returns <c>false</c> when it is older.
    /// </summary>
    public bool UpdateReputation(
        double reputation,
        DateTimeOffset calculatedAt)
    {
        if (!double.IsFinite(reputation) || reputation < 0 || reputation > 1)
        {
            throw new InvalidScoringDataException($"'{nameof(reputation)}' must be from 0 to 1.");
        }

        if (calculatedAt < ReputationCalculatedAt)
        {
            return false;
        }

        Reputation = reputation;
        ReputationCalculatedAt = calculatedAt;
        MarkAsUpdated(calculatedAt);

        return true;
    }

    /// <summary>
    ///     Returns whether the master can serve a request of the category at the location regardless of the moment:
    ///     a verified category, a work schedule and a zone that covers the address. Distributions are planned
    ///     with this check, so masters who are temporarily unavailable still get the request once they are back.
    /// </summary>
    public bool CanServe(
        Guid categoryId,
        Coordinates location)
    {
        ArgumentNullException.ThrowIfNull(location);

        return ServiceArea is not null
            && WorkSchedule is not null
            && _categoryIds.Contains(categoryId)
            && ServiceArea.Covers(location);
    }

    /// <summary>
    ///     Returns whether the master is a candidate for a request of the category at the location at the given
    ///     moment (FR-DSP-01): <see cref="CanServe"/>, available, working and not suspended.
    ///     The active requests limit and the cooldown are checked by <see cref="CanTakeOnAt"/>.
    /// </summary>
    public bool IsEligibleFor(
        Guid categoryId,
        Coordinates location,
        DateTimeOffset moment)
    {
        return CanServe(categoryId, location) && IsReceivingRequestsAt(moment);
    }

    /// <summary>
    ///     Returns whether a request of the category at the location may be shown or announced to the master
    ///     at the given moment: <see cref="IsEligibleFor"/> and <see cref="CanTakeOnAt"/>.
    /// </summary>
    public bool CanBeOfferedAt(
        Guid categoryId,
        Coordinates location,
        DispatchPolicy policy,
        DateTimeOffset moment)
    {
        return IsEligibleFor(categoryId, location, moment) && CanTakeOnAt(policy, moment);
    }

    /// <summary>
    ///     Returns whether the master receives requests at the given moment regardless of the address:
    ///     has verified categories, is available, working and not suspended.
    /// </summary>
    public bool IsReceivingRequestsAt(DateTimeOffset moment)
    {
        return WorkSchedule is not null
            && IsAvailable
            && _categoryIds.Count > 0
            && !IsSuspendedAt(moment)
            && WorkSchedule.IsWorkingAt(moment);
    }

    /// <summary>
    ///     Returns whether a suspension from Masters is in effect at the given moment.
    /// </summary>
    public bool IsSuspendedAt(DateTimeOffset moment) => SuspendedUntil is { } until && moment < until;

    /// <summary>
    ///     Calculates the indicators used for scoring at the given moment.
    /// </summary>
    public Performance PerformanceAt(DateTimeOffset moment)
    {
        var reliabilityStart = moment - DispatchRules.ReliabilityPeriod;
        var fairnessStart = moment - DispatchRules.FairnessPeriod;

        var counted = _finishedAssignments
            .Where(assignment => assignment.CountsForReliability && assignment.FinishedAt > reliabilityStart)
            .ToList();

        // A master without finished requests over the period has no record to judge, so a neutral rate applies
        // instead of 0; otherwise every newcomer would lose the whole reliability factor.
        var completionRate = counted.Count == 0
            ? DispatchRules.NeutralCompletionRate
            : (double)counted.Count(assignment => assignment.Outcome is AssignmentOutcome.Completed) / counted.Count;
        var noShowRate = counted.Count == 0
            ? 0
            : (double)counted.Count(assignment => assignment.Outcome is AssignmentOutcome.NoShow) / counted.Count;
        var acceptedLastWeek = _activeAssignments.Count(assignment => assignment.AcceptedAt > fairnessStart)
            + _finishedAssignments.Count(assignment => assignment.AcceptedAt > fairnessStart);

        return Performance.Of(Reputation, completionRate, noShowRate, CompletedRequests, acceptedLastWeek);
    }

    /// <summary>
    ///     Builds the candidate profile of the master for a request at the location. The scoring indicators and
    ///     the Trust measures that shape the wave plan are taken at the given moment; availability, schedule,
    ///     suspension and the load are checked when the request is shown or announced (<see cref="CanBeOfferedAt"/>).
    /// </summary>
    public CandidateProfile ProfileFor(
        Coordinates location,
        DateTimeOffset moment)
    {
        ArgumentNullException.ThrowIfNull(location);

        if (ServiceArea is null)
        {
            throw new InvalidScoringDataException("The master has no service area.");
        }

        return CandidateProfile.Of(
            Id,
            PerformanceAt(moment),
            ServiceArea.DistanceInKilometersTo(location),
            ServiceArea.ReachInKilometers,
            IsExcludedFromWaveOneAt(moment),
            HasActiveMeasure(MeasureKind.Restriction, moment));
    }

    /// <summary>
    ///     Takes on a request accepted in Requests. A repeated acceptance of the same request is ignored,
    ///     as is an acceptance that arrives after the request was already finished (events may arrive out of order).
    /// </summary>
    public void TakeOn(
        Guid requestId,
        DateTimeOffset acceptedAt)
    {
        if (HasActiveAssignment(requestId) || HasFinishedAssignment(requestId))
        {
            return;
        }

        _activeAssignments.Add(ActiveAssignment.Of(requestId, acceptedAt));

        if (LastAcceptedAt is null || acceptedAt > LastAcceptedAt)
        {
            LastAcceptedAt = acceptedAt;
        }

        MarkAsUpdated(acceptedAt);
    }

    /// <summary>
    ///     Returns whether the request is among the active requests of the master.
    /// </summary>
    public bool HasActiveAssignment(Guid requestId) =>
        _activeAssignments.Exists(assignment => assignment.RequestId == requestId);

    /// <summary>
    ///     Returns whether the request is among the finished requests of the master kept for the reliability period.
    /// </summary>
    public bool HasFinishedAssignment(Guid requestId) =>
        _finishedAssignments.Exists(assignment => assignment.RequestId == requestId);

    /// <summary>
    ///     Records the reaction time of an acceptance and checks for automation (FR-DSP-07).
    ///     Returns <c>true</c> when automation is suspected for the first time since the last step-up confirmation.
    /// </summary>
    public bool RecordReaction(
        TimeSpan reactionTime,
        DateTimeOffset acceptedAt)
    {
        _acceptanceAttempts.Add(AcceptanceAttempt.Of(acceptedAt, reactionTime));
        ForgetOldAttempts();
        MarkAsUpdated(acceptedAt);

        if (IsStepUpRequired || !LooksAutomated())
        {
            return false;
        }

        IsStepUpRequired = true;
        AutomationSuspectedAt = acceptedAt;

        return true;
    }

    /// <summary>
    ///     Returns the median of the latest reaction times used to detect automation.
    /// </summary>
    public TimeSpan? MedianReactionTime()
    {
        if (_acceptanceAttempts.Count < DispatchRules.AutomationSampleSize)
        {
            return null;
        }

        var reactions = _acceptanceAttempts
            .OrderByDescending(attempt => attempt.AttemptedAt)
            .Take(DispatchRules.AutomationSampleSize)
            .Select(attempt => attempt.ReactionTime)
            .Order()
            .ToArray();

        var middle = reactions.Length / 2;

        return reactions.Length % 2 == 1
            ? reactions[middle]
            : (reactions[middle - 1] + reactions[middle]) / 2;
    }

    /// <summary>
    ///     Clears the step-up requirement after a human confirmed that the master is not automated.
    /// </summary>
    public void ConfirmStepUp(DateTimeOffset confirmedAt)
    {
        if (!IsStepUpRequired)
        {
            throw new StepUpNotRequiredException();
        }

        IsStepUpRequired = false;
        _acceptanceAttempts.Clear();
        MarkAsUpdated(confirmedAt);
    }

    /// <summary>
    ///     Frees the slot of a completed request and counts the completion.
    /// </summary>
    public void Complete(
        Guid requestId,
        DateTimeOffset completedAt)
    {
        if (Finish(requestId, AssignmentOutcome.Completed, completedAt))
        {
            CompletedRequests++;
        }
    }

    /// <summary>
    ///     Frees the slot of a request failed by a no-show of the master.
    /// </summary>
    public void RecordNoShow(
        Guid requestId,
        DateTimeOffset reportedAt)
    {
        Finish(requestId, AssignmentOutcome.NoShow, reportedAt);
    }

    /// <summary>
    ///     Frees the slot of a request cancelled by the client after acceptance.
    /// </summary>
    public void ReleaseAfterCancellation(
        Guid requestId,
        DateTimeOffset cancelledAt)
    {
        Finish(requestId, AssignmentOutcome.CancelledByClient, cancelledAt);
    }

    /// <summary>
    ///     Frees the slot of a request refused by the master and starts the cooldown (FR-DSP-06).
    /// </summary>
    public void ReleaseAfterRefusal(
        Guid requestId,
        DispatchPolicy policy,
        DateTimeOffset refusedAt)
    {
        ArgumentNullException.ThrowIfNull(policy);

        if (!Finish(requestId, AssignmentOutcome.RefusedByMaster, refusedAt))
        {
            return;
        }

        var cooldownUntil = refusedAt + policy.Limits.CooldownAfterRefusal;

        if (CooldownUntil is null || cooldownUntil > CooldownUntil)
        {
            CooldownUntil = cooldownUntil;
        }
    }

    /// <summary>
    ///     Applies an effect of a Trust measure. One Trust measure may have several effects.
    /// </summary>
    public void ApplyMeasure(
        Guid measureId,
        MeasureKind kind,
        DateTimeOffset startsAt,
        DateTimeOffset? endsAt)
    {
        if (_measures.Exists(measure => measure.Id == measureId && measure.Kind == kind))
        {
            throw new MeasureAlreadyAppliedException(measureId);
        }

        _measures.Add(Measure.Create(measureId, kind, startsAt, endsAt));
        MarkAsUpdated(startsAt);
    }

    /// <summary>
    ///     Returns whether a Trust measure with the identifier was applied.
    /// </summary>
    public bool HasMeasure(Guid measureId) => _measures.Exists(measure => measure.Id == measureId);

    /// <summary>
    ///     Lifts all effects of a Trust measure, for example after a human review or an appeal.
    /// </summary>
    public void LiftMeasure(
        Guid measureId,
        DateTimeOffset liftedAt)
    {
        var applied = _measures.Where(measure => measure.Id == measureId).ToList();

        if (applied.Count == 0)
        {
            throw new MeasureNotFoundException(measureId);
        }

        foreach (var measure in applied.Where(measure => measure.LiftedAt is null))
        {
            measure.Lift(liftedAt);
        }

        MarkAsUpdated(liftedAt);
    }

    /// <summary>
    ///     Returns whether the master can be offered more requests: below the active requests limit,
    ///     not cooling down, not throttled and without a pending step-up verification.
    /// </summary>
    public bool CanTakeOnAt(
        DispatchPolicy policy,
        DateTimeOffset moment)
    {
        ArgumentNullException.ThrowIfNull(policy);

        return _activeAssignments.Count < policy.Limits.ActiveRequestsLimit
            && !IsCoolingDownAt(moment)
            && NextAcceptanceAllowedAt(policy, moment) is null
            && !IsStepUpRequiredAt(moment);
    }

    /// <summary>
    ///     Returns whether a cooldown is in effect: after a refusal or as a Trust measure.
    /// </summary>
    public bool IsCoolingDownAt(DateTimeOffset moment) => CooldownEndAt(moment) is not null;

    /// <summary>
    ///     Returns the end of the cooldown in effect at the given moment.
    /// </summary>
    public DateTimeOffset? CooldownEndAt(DateTimeOffset moment)
    {
        var ends = _measures
            .Where(measure => measure.Kind is MeasureKind.Cooldown && measure.IsActiveAt(moment))
            .Select(measure => measure.EndsAt ?? DateTimeOffset.MaxValue)
            .ToList();

        if (CooldownUntil > moment)
        {
            ends.Add(CooldownUntil.Value);
        }

        return ends.Count == 0 ? null : ends.Max();
    }

    /// <summary>
    ///     Returns when a throttled master may get requests again, or <c>null</c> when the master is not throttled.
    /// </summary>
    public DateTimeOffset? NextAcceptanceAllowedAt(
        DispatchPolicy policy,
        DateTimeOffset moment)
    {
        ArgumentNullException.ThrowIfNull(policy);

        if (!HasActiveMeasure(MeasureKind.AcceptanceThrottle, moment) || LastAcceptedAt is null)
        {
            return null;
        }

        var nextAllowedAt = LastAcceptedAt.Value + policy.Limits.ThrottledAcceptanceInterval;

        return moment < nextAllowedAt ? nextAllowedAt : null;
    }

    /// <summary>
    ///     Returns whether the master must pass the step-up verification: after suspected automation or by a Trust measure.
    /// </summary>
    public bool IsStepUpRequiredAt(DateTimeOffset moment) =>
        IsStepUpRequired || HasActiveMeasure(MeasureKind.StepUpVerification, moment);

    /// <summary>
    ///     Returns whether the master must not be offered requests in wave 1.
    /// </summary>
    public bool IsExcludedFromWaveOneAt(DateTimeOffset moment)
    {
        return HasActiveMeasure(MeasureKind.Restriction, moment) || HasActiveMeasure(MeasureKind.WaveOneExclusion, moment);
    }

    /// <summary>
    ///     Returns whether the score of the master is lowered at the given moment.
    /// </summary>
    public bool IsRestrictedAt(DateTimeOffset moment) => HasActiveMeasure(MeasureKind.Restriction, moment);

    private bool HasActiveMeasure(
        MeasureKind kind,
        DateTimeOffset moment)
    {
        return _measures.Exists(measure => measure.Kind == kind && measure.IsActiveAt(moment));
    }

    /// <summary>
    ///     Moves the request to the finished ones; returns <c>false</c> when it was already finished.
    ///     When the end arrives before the acceptance (events may arrive out of order), the request is recorded as
    ///     finished without an acceptance moment, so the late acceptance does not occupy a slot.
    /// </summary>
    private bool Finish(
        Guid requestId,
        AssignmentOutcome outcome,
        DateTimeOffset finishedAt)
    {
        if (HasFinishedAssignment(requestId))
        {
            return false;
        }

        var assignment = _activeAssignments.Find(active => active.RequestId == requestId);

        if (assignment is null)
        {
            _finishedAssignments.Add(FinishedAssignment.WithoutAcceptance(requestId, outcome, finishedAt));
        }
        else
        {
            _activeAssignments.Remove(assignment);
            _finishedAssignments.Add(FinishedAssignment.Of(assignment, outcome, finishedAt));
        }

        _finishedAssignments.RemoveAll(finished => finished.FinishedAt <= finishedAt - DispatchRules.ReliabilityPeriod);
        MarkAsUpdated(finishedAt);

        return true;
    }

    private bool LooksAutomated() =>
        MedianReactionTime() is { } median && median < DispatchRules.AutomationReactionThreshold;

    private void ForgetOldAttempts()
    {
        _acceptanceAttempts.Sort((left, right) => left.AttemptedAt.CompareTo(right.AttemptedAt));

        if (_acceptanceAttempts.Count > DispatchRules.AutomationSampleSize)
        {
            _acceptanceAttempts.RemoveRange(0, _acceptanceAttempts.Count - DispatchRules.AutomationSampleSize);
        }
    }
}